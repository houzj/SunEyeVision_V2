
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807281a0(undefined8 *param_1,longlong param_2,longlong param_3)

{
  char *pcVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  uint uVar8;
  longlong lVar9;
  bool bVar10;
  undefined1 auStack_108 [32];
  longlong lStack_e8;
  undefined1 uStack_d8;
  undefined1 auStack_d7 [3];
  uint uStack_d4;
  undefined8 uStack_d0;
  undefined8 *puStack_c8;
  undefined1 auStack_c0 [56];
  undefined1 auStack_88 [55];
  char acStack_51 [17];
  ulonglong uStack_40;
  
  uStack_d0 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  lVar9 = 0;
  uStack_d4 = 0;
  puStack_c8 = param_1;
  iVar3 = sprintf(acStack_51 + 1,&UNK_180770a20,_UNK_180770ad8);
  bVar10 = acStack_51[1] != '1';
  if (bVar10) {
    auStack_d7[0] = 0;
    uVar4 = func_0x0001806e5510(auStack_88,3,&UNK_180770a28,0x3f);
    uStack_d4 = 1;
    uVar4 = FUN_1806e5700(uVar4,&UNK_180770a68);
    func_0x0001806e5630(auStack_d7,uVar4);
  }
  uVar8 = (uint)bVar10;
  if (bVar10) {
    uVar8 = 0;
    uStack_d4 = 0;
    FUN_1806e55d0(auStack_88);
  }
  if (acStack_51[iVar3] != '5') {
    uStack_d8 = 0;
    uVar4 = func_0x0001806e5510(auStack_c0,3,&UNK_180770a28,0x40);
    uVar8 = uVar8 | 2;
    uStack_d4 = uVar8;
    uVar4 = FUN_1806e5700(uVar4,&UNK_180770a90);
    func_0x0001806e5630(&uStack_d8,uVar4);
  }
  if ((uVar8 & 2) != 0) {
    uVar8 = uVar8 & 0xfffffffd;
    uStack_d4 = uVar8;
    FUN_1806e55d0(auStack_c0);
  }
  if (6 < iVar3) {
    uStack_d8 = 0;
    uVar4 = func_0x0001806e5510(auStack_c0,3,&UNK_180770a28,0x41);
    uVar8 = uVar8 | 4;
    uStack_d4 = uVar8;
    uVar4 = FUN_1806e5700(uVar4,&UNK_180770ab8);
    func_0x0001806e5630(&uStack_d8,uVar4);
  }
  if ((uVar8 & 4) != 0) {
    uVar8 = uVar8 & 0xfffffffb;
    uStack_d4 = uVar8;
    FUN_1806e55d0(auStack_c0);
  }
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  uStack_d4 = uVar8 | 8;
  lVar5 = -1;
  do {
    lVar5 = lVar5 + 1;
  } while (*(char *)(param_2 + lVar5) != '\0');
  lVar5 = (longlong)iVar3 + -3 + lVar5;
  if ((param_1[3] != lVar5) && (cVar2 = FUN_180578080(param_1,lVar5,1), cVar2 != '\0')) {
    param_1[2] = 0;
    puVar6 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar6 = (undefined8 *)*param_1;
    }
    *(undefined1 *)puVar6 = 0;
  }
  puVar6 = param_1;
  if (0xf < (ulonglong)param_1[3]) {
    puVar6 = (undefined8 *)*param_1;
  }
  puVar7 = param_1;
  if (0xf < (ulonglong)param_1[3]) {
    puVar7 = (undefined8 *)*param_1;
  }
  lStack_e8 = param_3;
  FUN_180728560(param_1,param_1[2] + (longlong)puVar7,param_1[2] + (longlong)puVar6,param_2);
  FUN_180581e20(param_1,acStack_51 + 2,(longlong)(iVar3 + -2));
  pcVar1 = (char *)(param_3 + 1);
  if (*pcVar1 != '\0') {
    lVar9 = -1;
    do {
      lVar9 = lVar9 + 1;
    } while (pcVar1[lVar9] != '\0');
  }
  FUN_180581e20(param_1,pcVar1,lVar9);
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_108);
  return;
}

