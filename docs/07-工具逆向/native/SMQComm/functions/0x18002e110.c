// rea decompile_all
// name: FUN_18002e110
// address: 0x18002e110
// body: available
// range: 0x18002e110-0x18002e499 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18002e110(undefined4 param_1,int param_2,undefined8 *param_3)

{
  byte bVar1;
  uint uVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  uint uVar8;
  code *pcVar9;
  _FILETIME local_res18;
  undefined8 in_stack_ffffffffffffffd0;
  undefined8 *puVar10;
  undefined4 uVar11;
  undefined8 in_stack_ffffffffffffffd8;
  undefined8 *puVar12;
  undefined4 uVar14;
  undefined8 uVar13;
  undefined8 in_stack_ffffffffffffffe0;
  undefined4 uVar16;
  undefined8 uVar15;
  undefined8 in_stack_ffffffffffffffe8;
  undefined4 uVar17;
  undefined8 in_stack_fffffffffffffff0;
  undefined4 uVar19;
  undefined8 uVar18;
  
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffffd0 >> 0x20);
  uVar16 = (undefined4)((ulonglong)in_stack_ffffffffffffffe0 >> 0x20);
  uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffffd8 >> 0x20);
  uVar19 = (undefined4)((ulonglong)in_stack_fffffffffffffff0 >> 0x20);
  uVar17 = (undefined4)((ulonglong)in_stack_ffffffffffffffe8 >> 0x20);
  if (param_3 == (undefined8 *)0x0) {
    cVar3 = FUN_180002bf0(4);
    if (cVar3 == '\0') {
      return;
    }
    uVar5 = FUN_180002910();
    FUN_180002af0(uVar5,4,"[%s@%d] %s","pfnRealRecvDataCB",0xa2,"pIocpTcp == NULL");
    return;
  }
  cVar3 = FUN_180002bf0(1);
  if (cVar3 != '\0') {
    uVar5 = param_3[8];
    uVar6 = FUN_180002910();
    uVar13 = CONCAT44(uVar17,param_2);
    uVar7 = param_3[3];
    puVar10 = param_3;
    puVar12 = param_3;
    FUN_180002af0(uVar6,1,
                  "[%s@%d] pIocpTcp=%p, pstCycleBuffer=%p, pBuff=%p, nNumberOfBytes=%d,socket id[%d]"
                  ,"pfnRealRecvDataCB",0xa7,param_3,param_3,uVar7,uVar13,uVar5);
    uVar11 = (undefined4)((ulonglong)puVar10 >> 0x20);
    uVar16 = (undefined4)((ulonglong)uVar7 >> 0x20);
    uVar14 = (undefined4)((ulonglong)puVar12 >> 0x20);
    uVar17 = (undefined4)((ulonglong)uVar13 >> 0x20);
    uVar19 = (undefined4)((ulonglong)uVar5 >> 0x20);
  }
  if (param_2 == 0) {
    pcVar9 = FUN_18002e110;
LAB_18002e47d:
    FUN_18002dd50(param_1,param_3,pcVar9);
    return;
  }
  param_3[0x17] = 0xffffffffffffffff;
  GetSystemTimeAsFileTime(&local_res18);
  *(int *)((longlong)param_3 + 0x24) = *(int *)((longlong)param_3 + 0x24) + param_2;
  param_3[0x1c] = (longlong)local_res18 / 10 + -0x295e9648864000;
  cVar3 = FUN_180002bf0(1);
  if (cVar3 != '\0') {
    uVar5 = param_3[8];
    bVar1 = *(byte *)((longlong)param_3 + 0x32);
    uVar7 = FUN_180002910();
    uVar18 = CONCAT44(uVar19,(uint)bVar1);
    uVar15 = CONCAT44(uVar16,param_2);
    uVar13 = CONCAT44(uVar14,*(undefined4 *)((longlong)param_3 + 0x24));
    uVar6 = CONCAT44(uVar11,*(undefined4 *)(param_3 + 5));
    FUN_180002af0(uVar7,1,
                  "[%s@%d] ----need recv len[%d],real recv len[%d]--this time recv data len[%d]---socket id[%d]--[%d]"
                  ,"pfnRealRecvDataCB",0xb5,uVar6,uVar13,uVar15,uVar5,uVar18);
    uVar16 = (undefined4)((ulonglong)uVar15 >> 0x20);
    uVar11 = (undefined4)((ulonglong)uVar6 >> 0x20);
    uVar14 = (undefined4)((ulonglong)uVar13 >> 0x20);
    uVar17 = (undefined4)((ulonglong)uVar5 >> 0x20);
    uVar19 = (undefined4)((ulonglong)uVar18 >> 0x20);
  }
  if (*(uint *)((longlong)param_3 + 0x24) < *(uint *)(param_3 + 5)) {
    FUN_18002dba0(param_3,FUN_18002e110);
    return;
  }
  if (*(uint *)((longlong)param_3 + 0x24) != *(uint *)(param_3 + 5)) {
    cVar3 = FUN_180002bf0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_180002910();
      FUN_180002af0(uVar5,4,"[%s@%d] want recv data len [%d],real recv data len[%d]",
                    "pfnRealRecvDataCB",0xe8,CONCAT44(uVar11,*(undefined4 *)(param_3 + 5)),
                    CONCAT44(uVar14,*(undefined4 *)((longlong)param_3 + 0x24)));
    }
    pcVar9 = (code *)0x0;
    param_1 = 0;
    goto LAB_18002e47d;
  }
  cVar3 = FUN_180002bf0(1);
  if (cVar3 != '\0') {
    uVar5 = param_3[8];
    bVar1 = *(byte *)((longlong)param_3 + 0x32);
    uVar6 = FUN_180002910();
    uVar13 = CONCAT44(uVar16,*(undefined4 *)(param_3 + 5));
    uVar7 = param_3[3];
    FUN_180002af0(uVar6,1,
                  "[%s@%d] pBuff=[%p]----,socket id[%d],struRecvBuf,dwNeedRecvDataLen[%d],struRecvBuf.bIsRecvHeader[%d],struRecvBuf dwBuffSize[%d]"
                  ,"pfnRealRecvDataCB",0xbf,uVar7,uVar5,uVar13,CONCAT44(uVar17,(uint)bVar1),
                  CONCAT44(uVar19,*(undefined4 *)(param_3 + 4)));
    uVar11 = (undefined4)((ulonglong)uVar7 >> 0x20);
    uVar16 = (undefined4)((ulonglong)uVar13 >> 0x20);
    uVar14 = (undefined4)((ulonglong)uVar5 >> 0x20);
  }
  if (*(char *)((longlong)param_3 + 0x32) != '\0') {
    iVar4 = FUN_18002df00(param_3,param_3);
    if (iVar4 == -1) {
      cVar3 = FUN_180002bf0(4);
      if (cVar3 == '\0') {
        return;
      }
      uVar5 = FUN_180002910();
      FUN_180002af0(uVar5,4,"[%s@%d] get need recv body status[%d],Header Len[%d]",
                    "pfnRealRecvDataCB",199,CONCAT44(uVar11,0xffffffff),
                    CONCAT44(uVar14,*(undefined4 *)((longlong)param_3 + 0xc)));
      return;
    }
    if (iVar4 != 0) goto LAB_18002e397;
  }
  if ((code *)param_3[0x19] != (code *)0x0) {
    (*(code *)param_3[0x19])(param_3,param_3);
  }
LAB_18002e397:
  *(int *)((longlong)param_3 + 0x2c) =
       *(int *)((longlong)param_3 + 0x2c) + *(int *)((longlong)param_3 + 0x24);
  uVar8 = *(int *)((longlong)param_3 + 0xc) - *(int *)((longlong)param_3 + 0x2c);
  *(undefined4 *)((longlong)param_3 + 0x24) = 0;
  uVar2 = *(uint *)(param_3 + 4);
  if (uVar8 < *(uint *)(param_3 + 4)) {
    uVar2 = uVar8;
  }
  *(uint *)(param_3 + 5) = uVar2;
  cVar3 = FUN_180002bf0(1);
  if (cVar3 != '\0') {
    uVar5 = param_3[8];
    bVar1 = *(byte *)(param_3 + 6);
    uVar7 = FUN_180002910();
    FUN_180002af0(uVar7,1,"[%s@%d] dwNeedRecvLen[%d],---SocketID[%d],struRecvBuf.bOnlyRecvOnce[%d]",
                  "pfnRealRecvDataCB",0xd8,CONCAT44(uVar11,*(undefined4 *)(param_3 + 5)),uVar5,
                  CONCAT44(uVar16,(uint)bVar1));
  }
  if (*(int *)(param_3 + 5) == 0) {
    param_3[5] = 0x18;
    param_3[4] = 0;
    *(undefined1 *)((longlong)param_3 + 0x32) = 1;
    *(undefined1 *)(param_3 + 6) = 0;
    *param_3 = 0;
    param_3[1] = 0;
    param_3[2] = 0;
  }
  FUN_18002dba0(param_3,FUN_18002e110);
  return;
}

