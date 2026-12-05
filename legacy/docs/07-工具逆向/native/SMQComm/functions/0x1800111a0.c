// rea decompile_all
// name: FUN_1800111a0
// address: 0x1800111a0
// body: available
// range: 0x1800111a0-0x1800112f4 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800111a0(undefined8 param_1,undefined8 param_2)

{
  codecvt<wchar_t,char,int> *this;
  undefined8 *puVar1;
  codecvt<wchar_t,char,int> *pcVar2;
  undefined1 auStack_c8 [32];
  undefined **local_a8 [2];
  _Locimp *local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  undefined2 local_70;
  undefined6 uStack_6e;
  undefined8 local_60;
  ulonglong local_58;
  undefined2 local_4c;
  undefined1 local_4a;
  ulonglong local_38;
  
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_c8;
  memset(local_a8,0,0x68);
  local_a8[0] = std::
                wstring_convert<std::codecvt_utf8<wchar_t,1114111,0>,wchar_t,std::allocator<wchar_t>,std::allocator<char>_>
                ::vftable;
  local_98 = std::locale::_Init(true);
  pcVar2 = (codecvt<wchar_t,char,int> *)0x0;
  local_78 = 0xf;
  local_80 = 0;
  local_90 = 0;
  local_58 = 7;
  local_60 = 0;
  local_70 = 0;
  local_4c = 0;
  local_4a = 0;
  this = operator_new(0x40);
  if (this != (codecvt<wchar_t,char,int> *)0x0) {
    std::codecvt<wchar_t,char,int>::codecvt<wchar_t,char,int>(this,0);
    *(undefined ***)this = std::codecvt_utf8<wchar_t,1114111,0>::vftable;
    pcVar2 = this;
  }
  FUN_18001be50(local_a8,pcVar2);
  FUN_18001add0(local_a8,param_1,param_2);
  local_a8[0] = std::
                wstring_convert<std::codecvt_utf8<wchar_t,1114111,0>,wchar_t,std::allocator<wchar_t>,std::allocator<char>_>
                ::vftable;
  if (7 < local_58) {
    operator_delete((void *)CONCAT62(uStack_6e,local_70));
  }
  local_58 = 7;
  local_60 = 0;
  local_70 = 0;
  if (0xf < local_78) {
    operator_delete((void *)CONCAT71(uStack_8f,local_90));
  }
  local_78 = 0xf;
  local_80 = 0;
  local_90 = 0;
  if ((local_98 != (_Locimp *)0x0) &&
     (puVar1 = (undefined8 *)(**(code **)(*(longlong *)local_98 + 0x10))(),
     puVar1 != (undefined8 *)0x0)) {
    (**(code **)*puVar1)(puVar1,1);
  }
  return param_1;
}

