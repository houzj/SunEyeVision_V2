// rea decompile_all
// name: FUN_18000f1f0
// address: 0x18000f1f0
// body: available
// range: 0x18000f1f0-0x18000f44c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_18000f1f0(longlong param_1,longlong param_2,int param_3)

{
  int *piVar1;
  LPCRITICAL_SECTION p_Var2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined1 *puVar7;
  undefined8 in_stack_ffffffffffffff38;
  undefined4 uVar9;
  undefined8 uVar8;
  undefined8 in_stack_ffffffffffffff40;
  undefined4 uVar10;
  undefined8 in_stack_ffffffffffffff48;
  undefined4 uVar11;
  undefined8 in_stack_ffffffffffffff50;
  undefined4 uVar12;
  longlong local_a8;
  int local_a0;
  undefined1 *local_98;
  int local_90;
  longlong local_88;
  int local_80;
  undefined1 *local_78;
  int local_70;
  undefined1 local_68 [16];
  undefined1 local_58 [16];
  undefined1 local_48 [16];
  undefined1 local_38 [16];
  
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff50 >> 0x20);
  uVar9 = (undefined4)((ulonglong)in_stack_ffffffffffffff38 >> 0x20);
  uVar10 = (undefined4)((ulonglong)in_stack_ffffffffffffff40 >> 0x20);
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffff48 >> 0x20);
  LOCK();
  piVar1 = (int *)(param_1 + 0x1b0);
  iVar4 = *piVar1;
  *piVar1 = *piVar1;
  UNLOCK();
  if ((iVar4 != 0) && (*(char *)(param_1 + 0x108) != '\0')) {
    p_Var2 = (LPCRITICAL_SECTION)(param_1 + 0x1c8);
    if (p_Var2 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Var2);
    }
    if (param_3 == 0) {
      local_78 = &DAT_180047190;
      local_70 = param_3;
      FUN_1800100f0(param_1 + 0x1f0,&local_78);
      puVar7 = local_68;
    }
    else {
      local_88 = param_2;
      local_80 = param_3;
      FUN_1800100f0(param_1 + 0x1f0,&local_88);
      puVar7 = local_48;
    }
    FUN_180010180(param_1 + 0x1f0,puVar7);
    if (p_Var2 != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(p_Var2);
    }
    return 0;
  }
  if (param_2 == 0) {
    cVar3 = FUN_180002bf0(1);
    if (cVar3 != '\0') {
      uVar5 = FUN_180002910();
      uVar6 = *(undefined8 *)(param_1 + 0x10);
      uVar10 = 0;
      uVar8 = CONCAT44(uVar9,0x5d);
      FUN_180002af0(uVar5,1,"[%s@%d] subject topic[%s],len[%d],socket id[%d]",
                    "CMQCommSubject::Subject",uVar8,0,CONCAT44(uVar11,param_3),uVar6);
      uVar9 = (undefined4)((ulonglong)uVar8 >> 0x20);
      uVar12 = (undefined4)((ulonglong)uVar6 >> 0x20);
    }
  }
  else {
    cVar3 = FUN_180002bf0(1);
    if (cVar3 != '\0') {
      uVar6 = FUN_180002910();
      uVar8 = CONCAT44(uVar10,param_3);
      uVar5 = CONCAT44(uVar9,0x61);
      FUN_180002af0(uVar6,1,"[%s@%d] subject topic len[%d],socket id[%d]","CMQCommSubject::Subject",
                    uVar5,uVar8,*(undefined8 *)(param_1 + 0x10));
      uVar9 = (undefined4)((ulonglong)uVar5 >> 0x20);
      uVar10 = (undefined4)((ulonglong)uVar8 >> 0x20);
    }
  }
  iVar4 = FUN_180004230(param_1,param_2,param_3,3);
  cVar3 = FUN_180002bf0(1);
  if (cVar3 != '\0') {
    uVar6 = FUN_180002910();
    FUN_180002af0(uVar6,1,"[%s@%d] subject topic len[%d],socket id[%d],Ret[%d]",
                  "CMQCommSubject::Subject",CONCAT44(uVar9,0x65),CONCAT44(uVar10,param_3),
                  *(undefined8 *)(param_1 + 0x10),CONCAT44(uVar12,iVar4));
  }
  if (iVar4 == 0) {
    p_Var2 = (LPCRITICAL_SECTION)(param_1 + 0x1c8);
    if (p_Var2 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Var2);
    }
    if (param_3 == 0) {
      local_98 = &DAT_180047190;
      local_90 = param_3;
      FUN_1800100f0(param_1 + 0x1f0,&local_98);
      puVar7 = local_58;
    }
    else {
      local_a8 = param_2;
      local_a0 = param_3;
      FUN_1800100f0(param_1 + 0x1f0,&local_a8);
      puVar7 = local_38;
    }
    FUN_180010180(param_1 + 0x1f0,puVar7);
    if (p_Var2 != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(p_Var2);
    }
  }
  return iVar4;
}

