
undefined8 FUN_1806619a0(longlong param_1,int param_2,undefined8 *param_3)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puStackX_8;
  int aiStackX_10 [2];
  longlong lStackX_18;
  undefined8 in_stack_ffffffffffffffb8;
  undefined4 uVar7;
  
  uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffffb8 >> 0x20);
  aiStackX_10[0] = param_2;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807e6f78,&UNK_1807e6f58,0x3f,*(undefined4 *)(param_1 + 0x50),
                  CONCAT44(uVar7,aiStackX_10[0]));
  }
  lVar1 = param_1 + 0x228;
  lStackX_18 = lVar1;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  puVar4 = *(undefined8 **)(param_1 + 0x218);
  cVar2 = *(char *)((longlong)puVar4[1] + 0x19);
  puStackX_8 = puVar4;
  puVar6 = (undefined8 *)puVar4[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar6 + 4) < aiStackX_10[0]) {
      puVar5 = (undefined8 *)puVar6[2];
      puVar6 = puStackX_8;
    }
    else {
      puVar5 = (undefined8 *)*puVar6;
    }
    puStackX_8 = puVar6;
    puVar6 = puVar5;
    cVar2 = *(char *)((longlong)puVar5 + 0x19);
  }
  if ((puStackX_8 == puVar4) || (aiStackX_10[0] < *(int *)(puStackX_8 + 4))) {
    puStackX_8 = puVar4;
  }
  if ((puStackX_8 != puVar4) && (cVar2 = FUN_18057a5b0(3), cVar2 != '\0')) {
    puVar4 = param_3;
    if (0xf < (ulonglong)param_3[3]) {
      puVar4 = (undefined8 *)*param_3;
    }
    puVar6 = puStackX_8 + 5;
    if (0xf < (ulonglong)puStackX_8[8]) {
      puVar6 = (undefined8 *)*puVar6;
    }
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,3,&UNK_1807e6fa0,&UNK_1807e6f58,0x44,aiStackX_10[0],puVar6,puVar4);
  }
  puVar4 = (undefined8 *)FUN_18065f5b0((longlong *)(param_1 + 0x218),aiStackX_10);
  if (puVar4 != param_3) {
    FUN_180577f30(puVar4,param_3,0,0xffffffffffffffff);
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return 0;
}

