// rea decompile_all
// name: FUN_180009a10
// address: 0x180009a10
// body: available
// range: 0x180009a10-0x180009b52 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180009a10(longlong *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  void *_Buf2;
  int iVar5;
  undefined8 *puVar6;
  ulonglong _Size;
  undefined4 uVar7;
  undefined4 uVar8;
  undefined4 uVar9;
  undefined4 uVar10;
  undefined4 uVar11;
  undefined8 local_88;
  undefined8 uStack_80;
  ulonglong local_78;
  void *local_68;
  ulonglong uStack_60;
  void *local_58;
  ulonglong uStack_50;
  
  local_58 = (void *)*param_2;
  uStack_50 = param_2[1];
  lVar2 = param_1[1];
  local_68 = *(void **)(lVar2 + 0x20);
  uStack_60 = *(ulonglong *)(lVar2 + 0x28);
  FUN_1800093b0((longlong *)(lVar2 + 0x38),&local_68);
  uVar4 = uStack_50;
  _Buf2 = local_58;
  puVar6 = *(undefined8 **)(lVar2 + 0x38);
  local_88 = 0;
  uStack_80 = 0;
  local_78 = 0;
  puVar1 = puVar6 + (ulonglong)*(uint *)(lVar2 + 0x40) * 5;
  if (puVar6 != puVar1) {
    do {
      local_68 = (void *)*puVar6;
      uVar3 = puVar6[1];
      _Size = uVar4;
      if (uVar3 < uVar4) {
        _Size = uVar3;
      }
      uStack_60 = uVar3;
      if ((_Size == 0) || (iVar5 = memcmp(local_68,_Buf2,_Size), iVar5 == 0)) {
        if (uVar3 != uVar4) {
          iVar5 = 1;
          if (uVar3 < uVar4) {
            iVar5 = -1;
          }
          if (iVar5 != 0) goto LAB_180009ad2;
        }
        local_78 = puVar6[4];
        iVar5 = (int)local_78;
        uVar7 = (undefined4)(local_78 >> 0x20);
        uVar8 = *(undefined4 *)(puVar6 + 2);
        uVar9 = *(undefined4 *)((longlong)puVar6 + 0x14);
        uVar10 = *(undefined4 *)(puVar6 + 3);
        uVar11 = *(undefined4 *)((longlong)puVar6 + 0x1c);
        if (iVar5 == 0) goto LAB_180009aec;
        goto LAB_180009af8;
      }
LAB_180009ad2:
      puVar6 = puVar6 + 5;
    } while (puVar6 != puVar1);
  }
  uVar9 = (undefined4)(local_88 >> 0x20);
  local_88 = local_88 & 0xffffffff00000000;
  uVar4 = local_88;
  uVar7 = (undefined4)(local_78 >> 0x20);
  local_78 = local_78 & 0xffffffff00000000;
  iVar5 = 0;
  local_88._0_4_ = 0;
  uVar8 = (undefined4)local_88;
  uVar10 = (undefined4)uStack_80;
  uVar11 = uStack_80._4_4_;
  local_88 = uVar4;
LAB_180009aec:
  FUN_1800023b0();
LAB_180009af8:
  local_78 = CONCAT44(uVar7,iVar5);
  local_88 = CONCAT44(uVar9,uVar8);
  uStack_80 = CONCAT44(uVar11,uVar10);
  FUN_18000a8c0(*param_1 + 0xc,&local_88);
  return;
}

