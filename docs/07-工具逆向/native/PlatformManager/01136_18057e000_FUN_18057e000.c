
undefined8 FUN_18057e000(undefined8 param_1,longlong param_2,longlong *param_3,longlong *param_4)

{
  char cVar1;
  uint uVar2;
  longlong lVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong *plVar6;
  ulonglong uVar7;
  longlong *plVar8;
  undefined8 in_stack_ffffffffffffff98;
  undefined4 uVar10;
  undefined8 uVar9;
  undefined8 in_stack_ffffffffffffffa0;
  undefined4 uVar11;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 auStack_40 [2];
  longlong lStack_38;
  undefined8 uStack_30;
  
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffffa0 >> 0x20);
  uVar10 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
  uStack_30 = 0xfffffffffffffffe;
  if ((param_2 == 0) || (param_4 == (longlong *)0x0)) {
    uVar4 = 0xe0000001;
  }
  else {
    uVar7 = 0;
    lVar3 = OpenFileMappingA(4,0,param_2);
    lVar5 = lVar3;
    lStack_38 = lVar3;
    if (lVar3 == 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar2 = GetLastError();
        uVar7 = (ulonglong)uVar2;
        uVar4 = FUN_18057a310();
        FUN_18057a4b0(uVar4,4,&UNK_1807c9870,&UNK_1807c9840,CONCAT44(uVar10,0xada),param_2,uVar2);
        uVar11 = (undefined4)((ulonglong)param_2 >> 0x20);
      }
      uStack_48 = 0xe0000002;
      lVar5 = func_0x0001807464e2(&uStack_48,&UNK_18084e2c8);
    }
    plVar6 = (longlong *)MapViewOfFile(lVar5,4,0,0,uVar7);
    uVar10 = (undefined4)(uVar7 >> 0x20);
    plVar8 = plVar6;
    if (plVar6 == (longlong *)0x0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar2 = GetLastError();
        plVar8 = (longlong *)(ulonglong)uVar2;
        uVar4 = FUN_18057a310();
        uVar9 = CONCAT44(uVar10,0xae2);
        FUN_18057a4b0(uVar4,4,&UNK_1807c98c0,&UNK_1807c9840,uVar9,CONCAT44(uVar11,uVar2));
        uVar10 = (undefined4)((ulonglong)uVar9 >> 0x20);
      }
      uStack_44 = 0xe0000002;
      plVar6 = (longlong *)func_0x0001807464e2(&uStack_44,&UNK_18084e2c8);
    }
    lVar5 = *plVar6;
    *param_4 = lVar5;
    if (lVar5 != 0) {
      lVar5 = func_0x000180745d3c(lVar5,0x180878bb9);
      *param_3 = lVar5;
      if (lVar5 == 0) {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar4 = FUN_18057a310();
          FUN_18057a4b0(uVar4,4,&UNK_1807c9900,&UNK_1807c9840,CONCAT44(uVar10,0xaee));
        }
        auStack_40[0] = 0xe0000002;
        lVar5 = func_0x0001807464e2(auStack_40,&UNK_18084e2c8);
      }
      func_0x000180746604(lVar5,plVar8 + 2,*param_4);
    }
    FUN_18058b380(plVar8);
    FUN_18058b3c0(lVar3);
    uVar4 = 0;
  }
  return uVar4;
}

