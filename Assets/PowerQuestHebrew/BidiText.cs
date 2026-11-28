using System.Collections.Generic;
using System.Text;

/// Turns text in reading (logical) order into display order, for renderers that draw glyphs strictly left to right,
/// like Unity's TextMesh. It works line by line, so the text has to be word-wrapped before it comes here.
///
/// It follows the implicit rules of the Unicode Bidirectional Algorithm (UAX #9: W1-W7, N0-N2, I1-I2, L1, L2, L4).
/// It does not handle explicit embedding or isolate characters, and it does no shaping, so Hebrew is covered and Arabic is not.
/// Unity rich-text tags (b, i, size, color, material) are kept around the same characters after reordering,
/// and a quad tag travels as one neutral unit.
public static class BidiText
{
	enum T : byte { L, R, AL, EN, ES, ET, AN, CS, NSM, WS, ON }

	struct Atom
	{
		public string s;    // one character, a surrogate pair, or a whole quad tag
		public T orig;      // class before the rules run
		public T type;      // class while the rules run
		public int level;
		public int style;   // index into the list of open-tag stacks
	}

	static readonly string[] STYLE_TAGS = { "b", "i", "size", "color", "material" };
	static readonly string TAG_QUAD = "quad";
	const string BRACKETS_OPEN = "([{";
	const string BRACKETS_CLOSE = ")]}";
	const string MIRROR_FROM = "()[]{}<>«»";
	const string MIRROR_TO = ")(][}{><»«";

	/// True if the text holds any right-to-left character. Text without one never needs reordering.
	public static bool HasRtl(string text)
	{
		if ( string.IsNullOrEmpty(text) )
			return false;
		for ( int i = 0; i < text.Length; ++i )
		{
			if ( IsRtlChar(text[i]) )
				return true;
		}
		return false;
	}

	/// True if the first letter in the text is a right-to-left one. Good enough for choosing a default direction.
	public static bool FirstStrongIsRtl(string text)
	{
		if ( string.IsNullOrEmpty(text) )
			return false;
		for ( int i = 0; i < text.Length; ++i )
		{
			char c = text[i];
			if ( IsRtlChar(c) )
				return true;
			if ( char.IsLetter(c) )
				return false;
		}
		return false;
	}

	/// Returns the text in display order. rtlBase is the direction of the paragraph: true when the language is right-to-left.
	public static string ToVisual(string text, bool rtlBase)
	{
		if ( HasRtl(text) == false )
			return text;

		List<string[]> styles = new List<string[]> { new string[0] };
		List<string> stack = new List<string>();
		int style = 0;

		List<Atom> line = new List<Atom>();
		StringBuilder result = new StringBuilder(text.Length + 16);
		int outStyle = 0;

		int i = 0;
		while ( i < text.Length )
		{
			char c = text[i];
			if ( c == '\n' )
			{
				EmitLine(line, rtlBase, styles, result, ref outStyle);
				line.Clear();
				result.Append('\n');
				++i;
				continue;
			}

			if ( c == '<' )
			{
				int end; string name; bool closing;
				if ( TryReadTag(text, i, out end, out name, out closing) )
				{
					if ( name == TAG_QUAD )
					{
						line.Add(new Atom { s = text.Substring(i, end - i + 1), orig = T.ON, type = T.ON, style = style });
						i = end + 1;
						continue;
					}
					bool changed = false;
					if ( closing == false )
					{
						stack.Add(text.Substring(i, end - i + 1));
						changed = true;
					}
					else
					{
						for ( int j = stack.Count - 1; j >= 0; --j )
						{
							if ( TagName(stack[j]) == name )
							{
								stack.RemoveAt(j);
								changed = true;
								break;
							}
						}
					}
					if ( changed )
					{
						styles.Add(stack.ToArray());
						style = styles.Count - 1;
						i = end + 1;
						continue;
					}
					// A closing tag with nothing to close is left as plain text
				}
			}

			string s;
			if ( char.IsHighSurrogate(c) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]) )
			{
				s = text.Substring(i, 2);
				i += 2;
			}
			else
			{
				s = c.ToString();
				++i;
			}
			T type = Classify(s);
			line.Add(new Atom { s = s, orig = type, type = type, style = style });
		}
		EmitLine(line, rtlBase, styles, result, ref outStyle);
		CloseTags(styles[outStyle], result);
		return result.ToString();
	}

	//
	// Tags
	//

	static bool TryReadTag(string text, int start, out int end, out string name, out bool closing)
	{
		end = -1; name = null; closing = false;
		int i = start + 1;
		if ( i < text.Length && text[i] == '/' )
		{
			closing = true;
			++i;
		}
		int nameStart = i;
		while ( i < text.Length && ((text[i] >= 'a' && text[i] <= 'z') || (text[i] >= 'A' && text[i] <= 'Z')) )
			++i;
		if ( i == nameStart )
			return false;
		name = text.Substring(nameStart, i - nameStart).ToLowerInvariant();
		if ( name != TAG_QUAD && System.Array.IndexOf(STYLE_TAGS, name) < 0 )
			return false;
		for ( ; i < text.Length; ++i )
		{
			char c = text[i];
			if ( c == '>' )
			{
				end = i;
				return true;
			}
			if ( c == '<' || c == '\n' )
				return false;
		}
		return false;
	}

	static string TagName(string openTag)
	{
		int i = 1;
		while ( i < openTag.Length && char.IsLetter(openTag[i]) )
			++i;
		return openTag.Substring(1, i - 1).ToLowerInvariant();
	}

	static void CloseTags(string[] open, StringBuilder result)
	{
		for ( int i = open.Length - 1; i >= 0; --i )
			result.Append("</").Append(TagName(open[i])).Append('>');
	}

	//
	// Character classes
	//

	static bool IsRtlChar(char c)
	{
		return (c >= 0x0590 && c <= 0x08FF) || (c >= 0xFB1D && c <= 0xFDFF) || (c >= 0xFE70 && c <= 0xFEFC) || c == 0x200F;
	}

	static T Classify(string s)
	{
		if ( s.Length > 1 )
			return char.IsLetter(s, 0) ? T.L : T.ON;
		char c = s[0];

		if ( c >= '0' && c <= '9' )
			return T.EN;
		if ( c == ' ' || c == '\t' || c == '\r' || c == 0x3000 )
			return T.WS;
		if ( c == '+' || c == '-' )
			return T.ES;
		if ( c == ',' || c == '.' || c == ':' || c == '/' || c == 0x00A0 )
			return T.CS;
		if ( c == '#' || c == '$' || c == '%' || c == 0x00B0 || c == 0x20AA || c == 0x20AC || (c >= 0x00A2 && c <= 0x00A5) )
			return T.ET;
		if ( c == 0x200E )
			return T.L;
		if ( c == 0x200F )
			return T.R;

		// Hebrew block: points and accents are marks, everything else (letters, maqaf, geresh, gershayim) is right-to-left
		if ( c >= 0x0590 && c <= 0x05FF )
		{
			if ( (c >= 0x0591 && c <= 0x05BD) || c == 0x05BF || c == 0x05C1 || c == 0x05C2 || c == 0x05C4 || c == 0x05C5 || c == 0x05C7 )
				return T.NSM;
			return T.R;
		}
		if ( c >= 0xFB1D && c <= 0xFB4F )
			return c == 0xFB1E ? T.NSM : T.R;

		System.Globalization.UnicodeCategory category = char.GetUnicodeCategory(c);
		if ( category == System.Globalization.UnicodeCategory.NonSpacingMark || category == System.Globalization.UnicodeCategory.EnclosingMark )
			return T.NSM;

		// Arabic-script blocks. Digits there are Arabic numbers; letters are reordered but not joined.
		if ( (c >= 0x0600 && c <= 0x08FF) || (c >= 0xFB50 && c <= 0xFDFF) || (c >= 0xFE70 && c <= 0xFEFC) )
		{
			if ( (c >= 0x0660 && c <= 0x0669) || c == 0x066B || c == 0x066C )
				return T.AN;
			return T.AL;
		}

		if ( char.IsLetter(c) )
			return T.L;
		return T.ON;
	}

	static bool IsNeutral(T t) { return t == T.WS || t == T.ON; }

	// Direction a resolved class counts as for the neutral rules: numbers act as right-to-left
	static T StrongDir(T t) { return t == T.L ? T.L : T.R; }

	//
	// One line
	//

	static void EmitLine(List<Atom> line, bool rtlBase, List<string[]> styles, StringBuilder result, ref int outStyle)
	{
		int n = line.Count;
		if ( n == 0 )
			return;

		Atom[] a = line.ToArray();
		int baseLevel = rtlBase ? 1 : 0;
		T e = rtlBase ? T.R : T.L; // embedding direction; also stands in for the start and end of the line

		// W1: a mark takes the class of what it sits on
		for ( int i = 0; i < n; ++i )
		{
			if ( a[i].type == T.NSM )
				a[i].type = i == 0 ? e : a[i - 1].type;
		}
		// W2: European digits after Arabic letters become Arabic numbers
		T lastStrong = e;
		for ( int i = 0; i < n; ++i )
		{
			T t = a[i].type;
			if ( t == T.L || t == T.R || t == T.AL )
				lastStrong = t;
			else if ( t == T.EN && lastStrong == T.AL )
				a[i].type = T.AN;
		}
		// W3
		for ( int i = 0; i < n; ++i )
		{
			if ( a[i].type == T.AL )
				a[i].type = T.R;
		}
		// W4: one separator between two numbers joins them
		for ( int i = 1; i < n - 1; ++i )
		{
			T t = a[i].type; T prev = a[i - 1].type; T next = a[i + 1].type;
			if ( t == T.ES && prev == T.EN && next == T.EN )
				a[i].type = T.EN;
			else if ( t == T.CS && prev == next && (prev == T.EN || prev == T.AN) )
				a[i].type = prev;
		}
		// W5: number terminators next to a number join it
		for ( int i = 0; i < n; ++i )
		{
			if ( a[i].type != T.ET )
				continue;
			int j = i;
			while ( j < n && a[j].type == T.ET )
				++j;
			if ( (i > 0 && a[i - 1].type == T.EN) || (j < n && a[j].type == T.EN) )
			{
				for ( int k = i; k < j; ++k )
					a[k].type = T.EN;
			}
			i = j - 1;
		}
		// W6: the separators and terminators that are left are plain neutrals
		for ( int i = 0; i < n; ++i )
		{
			T t = a[i].type;
			if ( t == T.ES || t == T.ET || t == T.CS )
				a[i].type = T.ON;
		}
		// W7: European digits after Latin text behave as Latin text
		lastStrong = e;
		for ( int i = 0; i < n; ++i )
		{
			T t = a[i].type;
			if ( t == T.L || t == T.R )
				lastStrong = t;
			else if ( t == T.EN && lastStrong == T.L )
				a[i].type = T.L;
		}

		ResolveBrackets(a, e);

		// N1, N2: neutrals between two runs of the same direction take it, the rest take the line's direction
		for ( int i = 0; i < n; ++i )
		{
			if ( IsNeutral(a[i].type) == false )
				continue;
			int j = i;
			while ( j < n && IsNeutral(a[j].type) )
				++j;
			T before = i == 0 ? e : StrongDir(a[i - 1].type);
			T after = j == n ? e : StrongDir(a[j].type);
			T resolved = before == after ? before : e;
			for ( int k = i; k < j; ++k )
				a[k].type = resolved;
			i = j - 1;
		}

		// I1, I2
		for ( int i = 0; i < n; ++i )
		{
			T t = a[i].type;
			int level = baseLevel;
			if ( baseLevel == 0 )
			{
				if ( t == T.R ) level = 1;
				else if ( t == T.EN || t == T.AN ) level = 2;
			}
			else if ( t == T.L || t == T.EN || t == T.AN )
			{
				level = 2;
			}
			a[i].level = level;
		}
		// L1: spaces at the end of the line stay at the line's own level
		for ( int i = n - 1; i >= 0 && a[i].orig == T.WS; --i )
			a[i].level = baseLevel;

		int maxLevel = baseLevel;
		int minOdd = int.MaxValue;
		for ( int i = 0; i < n; ++i )
		{
			if ( a[i].level > maxLevel ) maxLevel = a[i].level;
			if ( (a[i].level & 1) == 1 && a[i].level < minOdd ) minOdd = a[i].level;
		}

		// L2: reverse every run at or above each level, from the highest level down to the lowest odd one
		if ( minOdd != int.MaxValue )
		{
			for ( int level = maxLevel; level >= minOdd; --level )
			{
				for ( int i = 0; i < n; ++i )
				{
					if ( a[i].level < level )
						continue;
					int j = i;
					while ( j < n && a[j].level >= level )
						++j;
					System.Array.Reverse(a, i, j - i);
					i = j - 1;
				}
			}
		}

		for ( int i = 0; i < n; ++i )
		{
			if ( a[i].style != outStyle )
			{
				CloseTags(styles[outStyle], result);
				string[] open = styles[a[i].style];
				for ( int k = 0; k < open.Length; ++k )
					result.Append(open[k]);
				outStyle = a[i].style;
			}
			// L4: brackets in right-to-left runs are mirrored
			if ( (a[i].level & 1) == 1 && a[i].s.Length == 1 )
			{
				int mirror = MIRROR_FROM.IndexOf(a[i].s[0]);
				if ( mirror >= 0 )
				{
					result.Append(MIRROR_TO[mirror]);
					continue;
				}
			}
			result.Append(a[i].s);
		}
	}

	// N0: a bracket pair takes one direction as a pair, decided by what is inside it and what comes before it
	static void ResolveBrackets(Atom[] a, T e)
	{
		int n = a.Length;
		List<int> openStack = null;
		List<int> pairs = null; // open index, close index, ...
		for ( int i = 0; i < n; ++i )
		{
			if ( a[i].type != T.ON || a[i].s.Length != 1 )
				continue;
			char c = a[i].s[0];
			if ( BRACKETS_OPEN.IndexOf(c) >= 0 )
			{
				if ( openStack == null )
					openStack = new List<int>();
				if ( openStack.Count >= 63 )
					break;
				openStack.Add(i);
			}
			else if ( openStack != null )
			{
				int kind = BRACKETS_CLOSE.IndexOf(c);
				if ( kind < 0 )
					continue;
				for ( int j = openStack.Count - 1; j >= 0; --j )
				{
					if ( a[openStack[j]].s[0] == BRACKETS_OPEN[kind] )
					{
						if ( pairs == null )
							pairs = new List<int>();
						pairs.Add(openStack[j]);
						pairs.Add(i);
						openStack.RemoveRange(j, openStack.Count - j);
						break;
					}
				}
			}
		}
		if ( pairs == null )
			return;

		// Pairs are handled in the order their opening brackets appear
		int count = pairs.Count / 2;
		int[] order = new int[count];
		for ( int i = 0; i < count; ++i )
			order[i] = i;
		System.Array.Sort(order, (x, y) => pairs[x * 2].CompareTo(pairs[y * 2]));

		T o = e == T.L ? T.R : T.L;
		for ( int p = 0; p < count; ++p )
		{
			int open = pairs[order[p] * 2];
			int close = pairs[order[p] * 2 + 1];
			bool foundE = false, foundO = false;
			for ( int i = open + 1; i < close; ++i )
			{
				T t = a[i].type;
				if ( t != T.L && t != T.R && t != T.EN && t != T.AN )
					continue;
				if ( StrongDir(t) == e ) { foundE = true; break; }
				foundO = true;
			}
			T resolved;
			if ( foundE )
			{
				resolved = e;
			}
			else if ( foundO )
			{
				T context = e;
				for ( int i = open - 1; i >= 0; --i )
				{
					T t = a[i].type;
					if ( t == T.L || t == T.R || t == T.EN || t == T.AN )
					{
						context = StrongDir(t);
						break;
					}
				}
				resolved = context == o ? o : e;
			}
			else
			{
				continue;
			}
			a[open].type = resolved;
			a[close].type = resolved;
		}
	}
}
