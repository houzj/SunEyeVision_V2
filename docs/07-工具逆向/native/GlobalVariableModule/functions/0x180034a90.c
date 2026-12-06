// rea decompile_all
// name: FUN_180034a90
// address: 0x180034a90
// body: available
// range: 0x180034a90-0x180034da0 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 *
FUN_180034a90(undefined8 param_1,undefined8 *param_2,undefined8 param_3,ios_base *param_4,
             char param_5,double param_6)

{
  uint uVar1;
  int iVar2;
  __int64 _Var3;
  char *_Format;
  undefined1 auStackY_118 [32];
  __uint64 local_c0;
  uint local_b0;
  ulonglong local_a8;
  ulonglong local_a0;
  longlong local_98;
  undefined1 local_90 [8];
  char local_88 [112];
  ulonglong local_18;
  
  local_18 = DAT_180067000 ^ (ulonglong)auStackY_118;
  _Var3 = std::ios_base::precision(param_4);
  if ((_Var3 < 1) && (uVar1 = std::ios_base::flags(param_4), (uVar1 & 0x2000) == 0)) {
    local_98 = 6;
  }
  else {
    local_98 = std::ios_base::precision(param_4);
  }
  if (local_98 < 0x25) {
    local_c0._0_4_ = (uint)local_98;
    local_b0 = (uint)local_c0;
  }
  else {
    local_b0 = 0x24;
  }
  local_c0 = local_98 - (int)local_b0;
  local_a0 = 0;
  local_a8 = 0;
  uVar1 = std::ios_base::flags(param_4);
  if (((uVar1 & 0x3000) == 0x2000) && (param_6 * 0.5 != param_6)) {
    if (param_6 < 0.0) {
      param_6 = -param_6;
    }
    for (; (1e+35 <= param_6 && (local_a0 < 5000)); local_a0 = local_a0 + 10) {
      param_6 = param_6 / 10000000000.0;
    }
    if (0.0 < param_6) {
      for (; ((9 < (longlong)local_c0 && (param_6 <= 1e-35)) && (local_a8 < 5000));
          local_a8 = local_a8 + 10) {
        param_6 = param_6 * 10000000000.0;
        local_c0 = local_c0 - 10;
      }
    }
  }
  uVar1 = std::ios_base::flags(param_4);
  _Format = Ffmt(param_1,local_90,'\0',uVar1);
  iVar2 = sprintf_s(local_88,0x6c,_Format,(ulonglong)local_b0);
  FUN_1800388f0(param_1,param_2,param_3,param_4,param_5,local_88,local_a0,local_a8,local_c0,
                (longlong)iVar2);
  return param_2;
}

