
int FUN_1805c9270(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined4 extraout_XMM0_Da;
  undefined *puStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined4 uStack_58;
  longlong *plStack_50;
  undefined8 uStack_48;
  longlong lStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined1 uStack_28;
  undefined4 uStack_24;
  longlong lStack_20;
  undefined4 uStack_18;
  undefined8 uStack_14;
  undefined1 uStack_c;
  
  if (param_2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807d2e10,&UNK_1807d2e40,0x828);
    }
    iVar4 = -0x1fffffff;
  }
  else {
    cVar3 = FUN_18057a5b0(0);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,0,&UNK_1807d2eb0,&UNK_1807d2e40,0x82b);
    }
    uStack_70 = 0xffffffffffffffff;
    uStack_68 = 0;
    lStack_40 = 0x180879250;
    uStack_60 = 0;
    uStack_58 = 0;
    plStack_50 = (longlong *)0x0;
    uStack_48 = 0;
    uStack_38 = 0;
    uStack_30 = 0;
    puStack_78 = &UNK_1807d4448;
    lStack_20 = 0x180879250;
    uStack_14 = 0xffffffffffffffff;
    uStack_18 = 4;
    uStack_c = 0;
    uStack_28 = 0;
    uStack_24 = 0;
    FUN_1806aba90(&lStack_20,&UNK_1807c90ad,0);
    uStack_14 = 0;
    FUN_1806af160(&puStack_78,param_2,0,0);
    for (plVar1 = plStack_50; plVar1 != (longlong *)0x0; plVar1 = (longlong *)plVar1[9]) {
      lVar6 = (**(code **)(*plVar1 + 0x30))(plVar1);
      if (lVar6 != 0) {
        lVar6 = (**(code **)(*plVar1 + 0x30))(plVar1);
        if (lVar6 != 0) {
          iVar4 = FUN_1805c27d0(extraout_XMM0_Da,lVar6,param_3);
          puStack_78 = &UNK_1807d4448;
          if (iVar4 == 0) {
            if (lStack_20 != 0x180879250) {
              ___V_YAXPEAX_Z();
            }
            puStack_78 = &UNK_1807ec820;
            plVar1 = plStack_50;
            while (plVar1 != (longlong *)0x0) {
              plVar2 = (longlong *)plVar1[9];
              (**(code **)*plVar1)(plVar1,1);
              plVar1 = plVar2;
            }
            if (lStack_40 != 0x180879250) {
              ___V_YAXPEAX_Z();
            }
            return 0;
          }
          if (lStack_20 != 0x180879250) {
            ___V_YAXPEAX_Z();
          }
          puStack_78 = &UNK_1807ec820;
          plVar1 = plStack_50;
          while (plVar1 != (longlong *)0x0) {
            plVar2 = (longlong *)plVar1[9];
            (**(code **)*plVar1)(plVar1,1);
            plVar1 = plVar2;
          }
          if (lStack_40 == 0x180879250) {
            return iVar4;
          }
          ___V_YAXPEAX_Z();
          return iVar4;
        }
        break;
      }
    }
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807d2328,&UNK_1807d2e40,0x83a);
    }
    puStack_78 = &UNK_1807d4448;
    if (lStack_20 != 0x180879250) {
      ___V_YAXPEAX_Z();
    }
    puStack_78 = &UNK_1807ec820;
    plVar1 = plStack_50;
    while (plVar1 != (longlong *)0x0) {
      plVar2 = (longlong *)plVar1[9];
      (**(code **)*plVar1)(plVar1,1);
      plVar1 = plVar2;
    }
    if (lStack_40 != 0x180879250) {
      ___V_YAXPEAX_Z();
    }
    iVar4 = -0x1ffffdf9;
  }
  return iVar4;
}

