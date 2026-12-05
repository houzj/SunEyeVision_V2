// rea decompile_all
// name: FUN_18003f950
// address: 0x18003f950
// body: available
// range: 0x18003f950-0x18003fb1b inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4 FUN_18003f950(undefined8 param_1,longlong *param_2,int param_3,int param_4)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  __uint64 _Var3;
  longlong lVar4;
  undefined1 *puVar5;
  undefined4 local_58;
  
  local_58 = 0;
  if (*param_2 == 0) {
    auVar2._8_8_ = 0;
    auVar2._0_8_ = (longlong)param_4;
    _Var3 = SUB168(ZEXT816(4) * auVar2,0);
    if (SUB168(ZEXT816(4) * auVar2,8) != 0) {
      _Var3 = 0xffffffffffffffff;
    }
    lVar4 = thunk_FUN_1800502e4(_Var3);
    *param_2 = lVar4;
    if (*param_2 == 0) {
      local_58 = 0xe0000002;
    }
    else {
      puVar5 = (undefined1 *)*param_2;
      for (lVar4 = (longlong)(param_4 * 4); lVar4 != 0; lVar4 = lVar4 + -1) {
        *puVar5 = 0;
        puVar5 = puVar5 + 1;
      }
    }
  }
  else if (param_3 == param_4) {
    puVar5 = (undefined1 *)*param_2;
    for (lVar4 = (longlong)(param_4 * 4); lVar4 != 0; lVar4 = lVar4 + -1) {
      *puVar5 = 0;
      puVar5 = puVar5 + 1;
    }
  }
  else {
    operator_delete__((void *)*param_2);
    *param_2 = 0;
    auVar1._8_8_ = 0;
    auVar1._0_8_ = (longlong)param_4;
    _Var3 = SUB168(ZEXT816(4) * auVar1,0);
    if (SUB168(ZEXT816(4) * auVar1,8) != 0) {
      _Var3 = 0xffffffffffffffff;
    }
    lVar4 = thunk_FUN_1800502e4(_Var3);
    *param_2 = lVar4;
    if (*param_2 == 0) {
      local_58 = 0xe0000002;
    }
    else {
      puVar5 = (undefined1 *)*param_2;
      for (lVar4 = (longlong)(param_4 * 4); lVar4 != 0; lVar4 = lVar4 + -1) {
        *puVar5 = 0;
        puVar5 = puVar5 + 1;
      }
    }
  }
  return local_58;
}

