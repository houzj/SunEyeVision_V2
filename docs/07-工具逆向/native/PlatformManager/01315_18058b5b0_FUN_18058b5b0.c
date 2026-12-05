
undefined4
FUN_18058b5b0(longlong param_1,ulonglong param_2,longlong param_3,longlong *param_4,
             longlong *param_5)

{
  char cVar1;
  uint uVar2;
  undefined8 uVar3;
  longlong lVar4;
  ulonglong *puVar5;
  undefined8 in_stack_ffffffffffffff98;
  undefined4 uVar6;
  undefined8 in_stack_ffffffffffffffa0;
  ulonglong uVar7;
  undefined4 uVar8;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 auStack_40 [2];
  undefined8 uStack_38;
  
  uVar8 = (undefined4)((ulonglong)in_stack_ffffffffffffffa0 >> 0x20);
  uVar6 = (undefined4)((ulonglong)in_stack_ffffffffffffff98 >> 0x20);
  uStack_38 = 0xfffffffffffffffe;
  if (((param_1 == 0) || (param_2 == 0)) || (param_3 == 0)) {
    auStack_40[0] = 0xe0000001;
    func_0x0001807464e2(auStack_40,&UNK_18084e2c8);
    return 0xe0000001;
  }
  uVar7 = param_2 + 0x10;
  FUN_18058b400(param_4,param_5);
  if (uVar7 == 0) {
    *param_4 = 0;
  }
  else {
    uVar3 = CONCAT44(uVar6,(int)uVar7);
    lVar4 = CreateFileMappingA(0xffffffffffffffff,0,4,uVar7 >> 0x20,uVar3,param_3);
    uVar8 = (undefined4)((ulonglong)param_3 >> 0x20);
    uVar6 = (undefined4)((ulonglong)uVar3 >> 0x20);
    *param_4 = lVar4;
    if (lVar4 != 0) goto code_r0x00018058b6b9;
  }
  cVar1 = FUN_18057a5b0(4);
  if (cVar1 != '\0') {
    uVar2 = GetLastError();
    param_2 = (ulonglong)uVar2;
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,4,&UNK_1807ca3a8,&UNK_1807ca390,CONCAT44(uVar6,0x1d0),uVar7,uVar2);
    uVar8 = (undefined4)(uVar7 >> 0x20);
  }
  uStack_48 = 0xe0000015;
  lVar4 = func_0x0001807464e2(&uStack_48,&UNK_18084e2c8);
code_r0x00018058b6b9:
  uVar6 = 0;
  puVar5 = (ulonglong *)MapViewOfFile(lVar4,0xf001f,0,0,0);
  *param_5 = (longlong)puVar5;
  if (puVar5 == (ulonglong *)0x0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = GetLastError();
      param_2 = (ulonglong)uVar2;
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807ca3e0,&UNK_1807ca390,CONCAT44(uVar6,0x1d9),
                    CONCAT44(uVar8,uVar2));
    }
    uStack_44 = 0xe0000015;
    puVar5 = (ulonglong *)func_0x0001807464e2(&uStack_44,&UNK_18084e2c8);
  }
  *puVar5 = param_2;
  func_0x000180746604(*param_5 + 0x10,param_1,param_2);
  return 0;
}

