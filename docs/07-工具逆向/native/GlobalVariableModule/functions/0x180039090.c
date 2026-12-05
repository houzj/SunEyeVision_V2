// rea decompile_all
// name: Ifmt
// address: 0x180039090
// body: available
// range: 0x180039090-0x180039215 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* Library Function - Multiple Matches With Same Base Name
    private: char * __ptr64 __cdecl std::num_put<char,class std::ostreambuf_iterator<char,struct
   std::char_traits<char> > >::_Ifmt(char * __ptr64,char const * __ptr64,int)const __ptr64
    private: char * __ptr64 __cdecl std::num_put<unsigned short,class
   std::ostreambuf_iterator<unsigned short,struct std::char_traits<unsigned short> > >::_Ifmt(char *
   __ptr64,char const * __ptr64,int)const __ptr64
    private: char * __ptr64 __cdecl std::num_put<wchar_t,class
   std::ostreambuf_iterator<wchar_t,struct std::char_traits<wchar_t> > >::_Ifmt(char * __ptr64,char
   const * __ptr64,int)const __ptr64
   
   Libraries: Visual Studio 2012, Visual Studio 2015, Visual Studio 2017, Visual Studio 2019 */

undefined1 * Ifmt(undefined8 param_1,undefined1 *param_2,char *param_3,uint param_4)

{
  char local_18;
  char local_17;
  char local_16;
  char *local_10;
  
  *param_2 = 0x25;
  local_10 = param_2 + 1;
  if ((param_4 & 0x20) != 0) {
    *local_10 = '+';
    local_10 = param_2 + 2;
  }
  if ((param_4 & 8) != 0) {
    *local_10 = '#';
    local_10 = local_10 + 1;
  }
  if (*param_3 == 'L') {
    *local_10 = 'I';
    local_10[1] = '6';
    local_10[2] = '4';
    local_10 = local_10 + 3;
  }
  else {
    *local_10 = *param_3;
    local_10 = local_10 + 1;
  }
  if ((param_4 & 0xe00) == 0x400) {
    local_16 = 'o';
  }
  else {
    if ((param_4 & 0xe00) == 0x800) {
      if ((param_4 & 4) == 0) {
        local_18 = 'x';
      }
      else {
        local_18 = 'X';
      }
      local_17 = local_18;
    }
    else {
      local_17 = param_3[1];
    }
    local_16 = local_17;
  }
  *local_10 = local_16;
  local_10[1] = '\0';
  return param_2;
}

