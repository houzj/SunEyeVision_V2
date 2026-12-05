// rea decompile_all
// name: FUN_180008310
// address: 0x180008310
// body: available
// range: 0x180008310-0x180008446 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180008310(longlong param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  ulonglong uVar2;
  void *_Buf2;
  ulonglong uVar3;
  int iVar4;
  undefined8 *puVar5;
  ulonglong _Size;
  undefined4 uVar6;
  undefined4 local_88;
  undefined4 uStack_84;
  undefined4 uStack_80;
  undefined4 uStack_7c;
  void *local_68;
  ulonglong uStack_60;
  void *local_58;
  ulonglong uStack_50;
  
  local_58 = (void *)*param_2;
  uStack_50 = param_2[1];
  local_68 = *(void **)(param_1 + 0x20);
  uStack_60 = *(ulonglong *)(param_1 + 0x28);
  FUN_1800093b0(param_1 + 0x38,&local_68);
  uVar3 = uStack_50;
  _Buf2 = local_58;
  puVar5 = *(undefined8 **)(param_1 + 0x38);
  puVar1 = puVar5 + (ulonglong)*(uint *)(param_1 + 0x40) * 5;
  if (puVar5 != puVar1) {
    do {
      local_68 = (void *)*puVar5;
      uVar2 = puVar5[1];
      _Size = uVar3;
      if (uVar2 < uVar3) {
        _Size = uVar2;
      }
      uStack_60 = uVar2;
      if ((_Size == 0) || (iVar4 = memcmp(local_68,_Buf2,_Size), iVar4 == 0)) {
        if (uVar2 != uVar3) {
          iVar4 = 1;
          if (uVar2 < uVar3) {
            iVar4 = -1;
          }
          if (iVar4 != 0) goto LAB_1800083d4;
        }
        iVar4 = (int)puVar5[4];
        uVar6 = (undefined4)((ulonglong)puVar5[4] >> 0x20);
        local_88 = *(undefined4 *)(puVar5 + 2);
        uStack_84 = *(undefined4 *)((longlong)puVar5 + 0x14);
        uStack_80 = *(undefined4 *)(puVar5 + 3);
        uStack_7c = *(undefined4 *)((longlong)puVar5 + 0x1c);
        if (iVar4 == 0) goto LAB_1800083f2;
        goto LAB_1800083fe;
      }
LAB_1800083d4:
      puVar5 = puVar5 + 5;
    } while (puVar5 != puVar1);
  }
  iVar4 = 0;
  uVar6 = 0;
  local_88 = 0;
  uStack_84 = 0;
  uStack_80 = 0;
  uStack_7c = 0;
LAB_1800083f2:
  FUN_1800023b0();
LAB_1800083fe:
  *(undefined4 *)(param_1 + 0x48) = local_88;
  *(undefined4 *)(param_1 + 0x4c) = uStack_84;
  *(undefined4 *)(param_1 + 0x50) = uStack_80;
  *(undefined4 *)(param_1 + 0x54) = uStack_7c;
  *(ulonglong *)(param_1 + 0x58) = CONCAT44(uVar6,iVar4);
  return;
}

