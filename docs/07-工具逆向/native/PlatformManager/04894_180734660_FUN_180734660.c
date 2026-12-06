
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180734660(longlong *param_1,int param_2,int param_3,undefined4 param_4)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined1 auStack_98 [32];
  undefined1 auStack_78 [8];
  undefined8 *puStack_70;
  undefined8 uStack_68;
  undefined1 auStack_60 [56];
  ulonglong uStack_28;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  puVar2 = (undefined8 *)*param_1;
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  puStack_70 = puVar2;
  puVar5 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar5 + 4) < param_2) {
      puVar4 = (undefined8 *)puVar5[2];
      puVar5 = puStack_70;
    }
    else {
      puVar4 = (undefined8 *)*puVar5;
    }
    puStack_70 = puVar5;
    puVar5 = puVar4;
    cVar1 = *(char *)((longlong)puVar4 + 0x19);
  }
  if ((puStack_70 == puVar2) || (param_2 < *(int *)(puStack_70 + 4))) {
    puStack_70 = puVar2;
  }
  puVar5 = puStack_70;
  if (puStack_70 == puVar2) {
    auStack_78[0] = 0;
    uVar3 = func_0x0001806e5510(auStack_60,3,&UNK_180772010,0x14a);
    puStack_70 = (undefined8 *)CONCAT44(puStack_70._4_4_,1);
    uVar3 = FUN_1806e5700(uVar3,&UNK_180772058);
    uVar3 = FUN_1806e5700(uVar3,&UNK_180772088);
    func_0x0001806e5630(auStack_78,uVar3);
    FUN_1806e55d0(auStack_60);
  }
  *(undefined4 *)(*(longlong *)(puVar5[5] + 8) + 8 + (longlong)param_3 * 4) = param_4;
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_98);
  return;
}

