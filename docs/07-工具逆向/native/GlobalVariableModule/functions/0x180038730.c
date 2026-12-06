// rea decompile_all
// name: Ffmt
// address: 0x180038730
// body: available
// range: 0x180038730-0x1800388e1 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* Library Function - Multiple Matches With Same Base Name
    private: char * __ptr64 __cdecl std::num_put<char,class std::ostreambuf_iterator<char,struct
   std::char_traits<char> > >::_Ffmt(char * __ptr64,char,int)const __ptr64
    private: char * __ptr64 __cdecl std::num_put<unsigned short,class
   std::ostreambuf_iterator<unsigned short,struct std::char_traits<unsigned short> > >::_Ffmt(char *
   __ptr64,char,int)const __ptr64
    private: char * __ptr64 __cdecl std::num_put<wchar_t,class
   std::ostreambuf_iterator<wchar_t,struct std::char_traits<wchar_t> > >::_Ffmt(char *
   __ptr64,char,int)const __ptr64
   
   Libraries: Visual Studio 2012, Visual Studio 2015, Visual Studio 2017 */

undefined1 * Ffmt(undefined8 param_1,undefined1 *param_2,char param_3,uint param_4)

{
  char *pcVar1;
  uint uVar2;
  char local_28;
  char local_27;
  char local_26;
  char local_25;
  char local_24;
  char local_23;
  char *local_18;
  
  *param_2 = 0x25;
  local_18 = param_2 + 1;
  if ((param_4 & 0x20) != 0) {
    *local_18 = 0x2b;
    local_18 = param_2 + 2;
  }
  if ((param_4 & 0x10) != 0) {
    *local_18 = 0x23;
    local_18 = local_18 + 1;
  }
  *local_18 = 0x2e;
  local_18[1] = 0x2a;
  pcVar1 = local_18 + 2;
  if (param_3 != '\0') {
    local_18[2] = param_3;
    pcVar1 = local_18 + 3;
  }
  local_18 = pcVar1;
  uVar2 = param_4 & 0x3000;
  if ((param_4 & 4) == 0) {
    if (uVar2 == 0x2000) {
      local_23 = 'f';
    }
    else {
      if (uVar2 == 0x3000) {
        local_24 = 'a';
      }
      else {
        if (uVar2 == 0x1000) {
          local_25 = 'e';
        }
        else {
          local_25 = 'g';
        }
        local_24 = local_25;
      }
      local_23 = local_24;
    }
    *local_18 = local_23;
  }
  else {
    if (uVar2 == 0x2000) {
      local_26 = 'f';
    }
    else {
      if (uVar2 == 0x3000) {
        local_27 = 'A';
      }
      else {
        if (uVar2 == 0x1000) {
          local_28 = 'E';
        }
        else {
          local_28 = 'G';
        }
        local_27 = local_28;
      }
      local_26 = local_27;
    }
    *local_18 = local_26;
  }
  local_18 = local_18 + 1;
  *local_18 = '\0';
  return param_2;
}

