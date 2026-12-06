
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180733100(longlong *param_1,int param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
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
  puVar5 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    if (*(int *)(puVar5 + 4) < param_2) {
      puVar4 = (undefined8 *)puVar5[2];
      puVar5 = puStack_60;
    }
    else {
      puVar4 = (undefined8 *)*puVar5;
    }
    puStack_60 = puVar5;
    puVar5 = puVar4;
    cVar1 = *(char *)((longlong)puVar4 + 0x19);
  }
  if ((puStack_60 == puVar2) || (param_2 < *(int *)(puStack_60 + 4))) {
    puStack_60 = puVar2;
  }
  puVar5 = puStack_60;
  if (puStack_60 == puVar2) {
    auStack_68[0] = 0;
    uVar3 = func_0x0001806e5510(auStack_50,3,&UNK_180772010,0x303);
    puStack_60 = (undefined8 *)CONCAT44(puStack_60._4_4_,1);
    uVar3 = FUN_1806e5700(uVar3,&UNK_180772058);
    uVar3 = FUN_1806e5700(uVar3,&UNK_180772088);
    func_0x0001806e5630(auStack_68,uVar3);
    FUN_1806e55d0(auStack_50);
  }
  switch(*(undefined4 *)(&UNK_180769320 + (ulonglong)*(byte *)(puVar5 + 6) * 4)) {
  case 1:
  case 2:
  case 3:
  case 4:
  case 5:
  case 6:
  case 7:
  case 8:
    *(int *)puVar5[5] = *(int *)puVar5[5] + -1;
    break;
  case 9:
    FUN_1806bcc90(puVar5[5]);
    break;
  case 10:
    FUN_1807330d0(puVar5[5]);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_88);
  return;
}

