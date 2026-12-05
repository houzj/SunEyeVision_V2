// rea decompile_all
// name: FUN_180015370
// address: 0x180015370
// body: available
// range: 0x180015370-0x180015495 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180015370(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  uint uVar1;
  int iVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  size_t _Size;
  void *_Src;
  uint uVar5;
  undefined1 auStack_78 [32];
  undefined8 local_58;
  undefined4 local_50;
  undefined8 local_48;
  undefined8 *local_40;
  size_t local_38;
  void *local_30;
  undefined8 local_28;
  ulonglong local_20;
  
  local_58 = 0xfffffffffffffffe;
  local_20 = DAT_18005c000 ^ (ulonglong)auStack_78;
  uVar1 = *(uint *)(param_2 + 0x40);
  if (uVar1 != 0) {
    if (*(longlong *)(param_1 + 8) == 0) {
      FUN_18001cb90(uVar1,param_4);
    }
    else {
      local_50 = 0;
      iVar2 = 0x1f;
      if ((uVar1 | 1) != 0) {
        for (; (uVar1 | 1) >> iVar2 == 0; iVar2 = iVar2 + -1) {
        }
      }
      uVar5 = (uint)((iVar2 + 1) * 0x4d1) >> 0xc;
      local_48 = 0;
      local_40 = (undefined8 *)0x0;
      local_38 = 0;
      local_30 = (void *)0x0;
      local_28 = 0;
      FUN_180011300(&local_48,
                    (uVar5 - (uVar1 < *(uint *)(&DAT_180045140 + (ulonglong)uVar5 * 4))) + 1,
                    (longlong *)(param_1 + 8),param_4);
      FUN_18001cb90(*(undefined4 *)(param_2 + 0x40),param_4);
      _Src = local_30;
      _Size = local_38;
      puVar4 = local_40;
      if ((local_38 != 0) && (local_30 != (void *)0x0)) {
        uVar3 = local_40[2] + local_38;
        if ((ulonglong)local_40[3] < uVar3) {
          (**(code **)*local_40)(local_40,uVar3);
        }
        memmove((void *)(puVar4[1] + puVar4[2]),_Src,_Size);
        puVar4[2] = uVar3;
      }
    }
  }
  return;
}

