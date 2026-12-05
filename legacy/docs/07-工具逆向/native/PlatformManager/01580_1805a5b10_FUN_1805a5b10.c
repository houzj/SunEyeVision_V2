
int FUN_1805a5b10(undefined8 param_1,int param_2,int param_3)

{
  undefined8 *puVar1;
  char cVar2;
  int iVar3;
  undefined8 *puVar4;
  longlong lVar5;
  undefined8 uVar6;
  undefined8 *puStack_20;
  undefined8 uStack_18;
  
  if ((param_2 - 21000U < 999) && (param_3 - 21000U < 999)) {
    uStack_18 = 0;
    puVar4 = (undefined8 *)FUN_1805a18b0(param_1,0,0);
    puStack_20 = puVar4;
    lVar5 = FUN_1805a2b50();
    uStack_18 = 1;
    puVar4[1] = lVar5;
    **(longlong **)(lVar5 + 8) = lVar5;
    uVar6 = FUN_1805d32d0();
    iVar3 = FUN_1805ec840(uVar6,param_2,&puStack_20);
    if (iVar3 != 0) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807cd880,&UNK_1807cd8b0,0x106,param_2,param_3);
      }
      puVar1 = puStack_20;
      puVar4 = (undefined8 *)*puStack_20;
      *puStack_20 = puStack_20;
      puStack_20[1] = puStack_20;
      while (puVar4 != puVar1) {
        puVar4 = (undefined8 *)*puVar4;
        __3_YAXPEAX_Z();
      }
      __3_YAXPEAX_Z(puVar1);
      return iVar3;
    }
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,2,&UNK_1807cd8e8,&UNK_1807cd8b0,0x109,param_2,param_3);
    }
    puVar1 = puStack_20;
    puVar4 = (undefined8 *)*puStack_20;
    *puStack_20 = puStack_20;
    puStack_20[1] = puStack_20;
    while (puVar4 != puVar1) {
      puVar4 = (undefined8 *)*puVar4;
      __3_YAXPEAX_Z();
    }
    __3_YAXPEAX_Z(puVar1);
  }
  return 0;
}

