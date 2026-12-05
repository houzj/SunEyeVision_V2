
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180732fa0(longlong *param_1,int param_2)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  int *piVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined1 auStack_88 [32];
  undefined1 auStack_68 [8];
  undefined8 *puStack_60;
  undefined8 uStack_58;
  undefined1 auStack_50 [56];
  ulonglong uStack_18;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  puVar2 = (undefined8 *)*param_1;
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  puStack_60 = puVar2;
  puVar7 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar7 + 4) < param_2) {
      puVar6 = (undefined8 *)puVar7[2];
      puVar7 = puStack_60;
    }
    else {
      puVar6 = (undefined8 *)*puVar7;
    }
    puStack_60 = puVar7;
    puVar7 = puVar6;
    cVar1 = *(char *)((longlong)puVar6 + 0x19);
  }
  if ((puStack_60 == puVar2) || (param_2 < *(int *)(puStack_60 + 4))) {
    puStack_60 = puVar2;
  }
  puVar7 = puStack_60;
  if (puStack_60 == puVar2) {
    auStack_68[0] = 0;
    uVar5 = func_0x0001806e5510(auStack_50,3,&UNK_180772010,0x32c);
    puStack_60 = (undefined8 *)CONCAT44(puStack_60._4_4_,1);
    uVar5 = FUN_1806e5700(uVar5,&UNK_180772058);
    uVar5 = FUN_1806e5700(uVar5,&UNK_180772088);
    func_0x0001806e5630(auStack_68,uVar5);
    FUN_1806e55d0(auStack_50);
  }
  lVar3 = puVar7[5];
  *(int *)(lVar3 + 8) = *(int *)(lVar3 + 8) + -1;
  **(int **)(lVar3 + 0x10) = **(int **)(lVar3 + 0x10) + -1;
  piVar4 = *(int **)(lVar3 + 0x10);
  if (*(int *)(lVar3 + 8) < *piVar4) {
    *(undefined8 *)(piVar4 + (longlong)*(int *)(lVar3 + 8) * 2 + 2) =
         *(undefined8 *)(piVar4 + (longlong)*piVar4 * 2 + 2);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_88);
  return;
}

