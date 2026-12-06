
int FUN_1806a0a10(longlong param_1,undefined4 param_2)

{
  undefined8 *puVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined4 auStackX_18 [2];
  undefined8 *puStackX_20;
  undefined8 in_stack_ffffffffffffffc8;
  undefined4 uVar10;
  undefined8 uVar9;
  
  uVar10 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    uVar9 = CONCAT44(uVar10,0x32);
    FUN_18057a4b0(uVar4,2,&UNK_1807eac30,&UNK_1807eab28,uVar9);
    uVar10 = (undefined4)((ulonglong)uVar9 >> 0x20);
  }
  FUN_1806a1cc0(param_1);
  iVar3 = FUN_1806a2190();
  if (iVar3 == 0) {
    if ((uRam00000001809767c4 & 1) == 0) {
      uRam00000001809767c4 = uRam00000001809767c4 | 1;
      FUN_1806a07f0();
      FUN_180745c88(&UNK_18075f4b0);
    }
    *(undefined8 *)(param_1 + 0x60) = 0x1809767d0;
    _snprintf(param_1 + 0x68,0x3f,&UNK_1807eac78);
    *(undefined4 *)(param_1 + 0xa8) = param_2;
    *(undefined4 *)(param_1 + 0xac) = 1;
    auStackX_18[0] = 2;
    puVar1 = *(undefined8 **)(param_1 + 8);
    cVar2 = *(char *)((longlong)puVar1[1] + 0x19);
    puVar8 = puVar1;
    puVar7 = (undefined8 *)puVar1[1];
    while (cVar2 == '\0') {
      if (*(int *)(puVar7 + 4) < 2) {
        puVar6 = (undefined8 *)puVar7[2];
        puVar7 = puVar8;
      }
      else {
        puVar6 = (undefined8 *)*puVar7;
      }
      puVar8 = puVar7;
      puVar7 = puVar6;
      cVar2 = *(char *)((longlong)puVar6 + 0x19);
    }
    if ((puVar8 == puVar1) || (2 < *(int *)(puVar8 + 4))) {
      puStackX_20 = (undefined8 *)auStackX_18;
      lVar5 = FUN_180660590(param_1 + 8);
      FUN_1806a2800(param_1 + 8,&puStackX_20,puVar8,lVar5 + 0x20,lVar5);
      puVar8 = puStackX_20;
    }
    FUN_180577de0(puVar8 + 5,&UNK_1807eac60,0x11);
    auStackX_18[0] = 3;
    puVar1 = *(undefined8 **)(param_1 + 8);
    cVar2 = *(char *)((longlong)puVar1[1] + 0x19);
    puVar8 = puVar1;
    puVar7 = (undefined8 *)puVar1[1];
    while (cVar2 == '\0') {
      if (*(int *)(puVar7 + 4) < 3) {
        puVar6 = (undefined8 *)puVar7[2];
        puVar7 = puVar8;
      }
      else {
        puVar6 = (undefined8 *)*puVar7;
      }
      puVar8 = puVar7;
      puVar7 = puVar6;
      cVar2 = *(char *)((longlong)puVar6 + 0x19);
    }
    if ((puVar8 == puVar1) || (3 < *(int *)(puVar8 + 4))) {
      puStackX_20 = (undefined8 *)auStackX_18;
      lVar5 = FUN_180660590(param_1 + 8);
      FUN_1806a2800(param_1 + 8,&puStackX_20,puVar8,lVar5 + 0x20,lVar5);
      puVar8 = puStackX_20;
    }
    FUN_180577de0(puVar8 + 5,&UNK_1807eab80,0x13);
    FUN_1806a0c60(param_1,2);
    FUN_1806a0c60(param_1,3);
    FUN_1806a1090(param_1,param_1 + 0x60);
    iVar3 = 0;
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807eabf8,&UNK_1807eab28,CONCAT44(uVar10,0x39),iVar3);
    }
  }
  return iVar3;
}

