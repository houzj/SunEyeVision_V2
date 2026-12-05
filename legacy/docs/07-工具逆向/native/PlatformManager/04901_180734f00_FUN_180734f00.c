
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180734f00(longlong *param_1,int param_2,int param_3,int param_4)

{
  char cVar1;
  undefined1 uVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  undefined8 *puVar10;
  undefined1 auStack_98 [32];
  undefined1 auStack_78 [8];
  undefined8 *puStack_70;
  undefined8 uStack_68;
  undefined1 auStack_60 [56];
  ulonglong uStack_28;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  lVar7 = (longlong)param_4;
  lVar8 = (longlong)param_3;
  puVar4 = (undefined8 *)*param_1;
  cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
  puStack_70 = puVar4;
  puVar10 = (undefined8 *)puVar4[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar10 + 4) < param_2) {
      puVar6 = (undefined8 *)puVar10[2];
      puVar10 = puStack_70;
    }
    else {
      puVar6 = (undefined8 *)*puVar10;
    }
    puStack_70 = puVar10;
    puVar10 = puVar6;
    cVar1 = *(char *)((longlong)puVar6 + 0x19);
  }
  if ((puStack_70 == puVar4) || (param_2 < *(int *)(puStack_70 + 4))) {
    puStack_70 = puVar4;
  }
  puVar10 = puStack_70;
  if (puStack_70 == puVar4) {
    auStack_78[0] = 0;
    uVar5 = func_0x0001806e5510(auStack_60,3,&UNK_180772010,0x336);
    puStack_70 = (undefined8 *)CONCAT44(puStack_70._4_4_,1);
    uVar5 = FUN_1806e5700(uVar5,&UNK_180772058);
    uVar5 = FUN_1806e5700(uVar5,&UNK_180772088);
    func_0x0001806e5630(auStack_78,uVar5);
    FUN_1806e55d0(auStack_60);
  }
  switch(*(undefined4 *)(&UNK_180769320 + (ulonglong)*(byte *)(puVar10 + 6) * 4)) {
  case 1:
  case 3:
  case 8:
    lVar9 = *(longlong *)(puVar10[5] + 8);
    uVar3 = *(undefined4 *)(lVar9 + 8 + lVar8 * 4);
    *(undefined4 *)(lVar9 + 8 + lVar8 * 4) = *(undefined4 *)(lVar9 + 8 + lVar7 * 4);
    *(undefined4 *)(lVar9 + 8 + lVar7 * 4) = uVar3;
    break;
  case 2:
  case 4:
    lVar9 = *(longlong *)(puVar10[5] + 8);
    goto code_r0x0001807350a8;
  case 5:
    lVar9 = *(longlong *)(puVar10[5] + 8);
    uVar5 = *(undefined8 *)(lVar9 + 8 + lVar8 * 8);
    *(undefined8 *)(lVar9 + 8 + lVar8 * 8) = *(undefined8 *)(lVar9 + 8 + lVar7 * 8);
    *(undefined8 *)(lVar9 + 8 + lVar7 * 8) = uVar5;
    break;
  case 6:
    lVar9 = *(longlong *)(puVar10[5] + 8);
    uVar3 = *(undefined4 *)(lVar9 + 8 + lVar8 * 4);
    *(undefined4 *)(lVar9 + 8 + lVar8 * 4) = *(undefined4 *)(lVar9 + 8 + lVar7 * 4);
    *(undefined4 *)(lVar9 + 8 + lVar7 * 4) = uVar3;
    break;
  case 7:
    lVar9 = *(longlong *)(puVar10[5] + 8);
    uVar2 = *(undefined1 *)(lVar8 + 8 + lVar9);
    *(undefined1 *)(lVar8 + 8 + lVar9) = *(undefined1 *)(lVar7 + 8 + lVar9);
    *(undefined1 *)(lVar7 + 8 + lVar9) = uVar2;
    break;
  case 9:
  case 10:
    lVar9 = *(longlong *)(puVar10[5] + 0x10);
code_r0x0001807350a8:
    uVar5 = *(undefined8 *)(lVar9 + 8 + lVar8 * 8);
    *(undefined8 *)(lVar9 + 8 + lVar8 * 8) = *(undefined8 *)(lVar9 + 8 + lVar7 * 8);
    *(undefined8 *)(lVar9 + 8 + lVar7 * 8) = uVar5;
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_98);
  return;
}

