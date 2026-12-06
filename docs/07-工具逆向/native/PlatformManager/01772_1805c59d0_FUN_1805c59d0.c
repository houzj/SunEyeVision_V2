
int FUN_1805c59d0(undefined8 param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4,
                 undefined8 param_5,undefined8 param_6,undefined8 param_7,undefined8 param_8,
                 undefined8 param_9,undefined8 param_10,undefined8 param_11,undefined8 param_12,
                 undefined8 param_13,undefined8 param_14,undefined8 param_15,undefined8 param_16,
                 undefined8 param_17,undefined8 param_18)

{
  longlong *plVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong *plVar6;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined8 in_stack_fffffffffffffef8;
  undefined4 uVar7;
  undefined *puStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined4 uStack_68;
  longlong *plStack_60;
  undefined8 uStack_58;
  longlong lStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined1 uStack_38;
  undefined4 uStack_34;
  longlong lStack_30;
  undefined4 uStack_28;
  undefined8 uStack_24;
  undefined1 uStack_1c;
  
  if (param_2[2] == 0) {
    iVar3 = -0x1fffffff;
  }
  else {
    cVar2 = FUN_18057a5b0(0);
    uVar7 = (undefined4)((ulonglong)in_stack_fffffffffffffef8 >> 0x20);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      in_stack_fffffffffffffef8 = CONCAT44(uVar7,0x454);
      FUN_18057a4b0(uVar4,0,&UNK_1807d2270,&UNK_1807d2290,in_stack_fffffffffffffef8);
    }
    uStack_80 = 0xffffffffffffffff;
    uStack_78 = 0;
    lStack_50 = 0x180879250;
    uStack_70 = 0;
    uStack_68 = 0;
    plStack_60 = (longlong *)0x0;
    uStack_58 = 0;
    uStack_48 = 0;
    uStack_40 = 0;
    puStack_88 = &UNK_1807d4448;
    lStack_30 = 0x180879250;
    uStack_24 = 0xffffffffffffffff;
    uStack_28 = 4;
    uStack_1c = 0;
    uStack_38 = 0;
    uStack_34 = 0;
    FUN_1806aba90(&lStack_30,&UNK_1807c90ad,0);
    uStack_24 = 0;
    if (0xf < (ulonglong)param_2[3]) {
      param_2 = (undefined8 *)*param_2;
    }
    lVar5 = FUN_1806af160(&puStack_88,param_2,0,0);
    uVar7 = (undefined4)((ulonglong)in_stack_fffffffffffffef8 >> 0x20);
    plVar1 = plStack_60;
    if (lVar5 == 0) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        FUN_18057a4b0(uVar4,4,&UNK_1807d2250,&UNK_1807d2290,CONCAT44(uVar7,0x45b));
      }
      puStack_88 = &UNK_1807d4448;
      if (lStack_30 != 0x180879250) {
        ___V_YAXPEAX_Z();
      }
      puStack_88 = &UNK_1807ec820;
      plVar1 = plStack_60;
      while (plVar6 = plVar1, plVar6 != (longlong *)0x0) {
        plVar1 = (longlong *)plVar6[9];
        if (plVar6 != (longlong *)0x0) {
          (**(code **)*plVar6)(plVar6,1);
        }
      }
      if (lStack_50 != 0x180879250) {
        ___V_YAXPEAX_Z();
      }
      iVar3 = -0x1ffffdff;
    }
    else {
      for (; plVar1 != (longlong *)0x0; plVar1 = (longlong *)plVar1[9]) {
        lVar5 = (**(code **)(*plVar1 + 0x30))(plVar1);
        uVar7 = (undefined4)((ulonglong)in_stack_fffffffffffffef8 >> 0x20);
        if (lVar5 != 0) {
          lVar5 = (**(code **)(*plVar1 + 0x30))(plVar1);
          if (lVar5 != 0) {
            iVar3 = FUN_1805c27d0(extraout_XMM0_Da,lVar5,param_3);
            if (iVar3 == 0) {
              iVar3 = FUN_1805c5750(extraout_XMM0_Da_00,lVar5,param_4,param_5,param_6,param_7,
                                    param_8,param_9,param_10,param_11,param_12,param_13,param_14,
                                    param_15,param_16,param_17,param_18);
              puStack_88 = &UNK_1807d4448;
              if (lStack_30 != 0x180879250) {
                ___V_YAXPEAX_Z();
              }
              puStack_88 = &UNK_1807ec820;
              plVar1 = plStack_60;
              while (plVar1 != (longlong *)0x0) {
                plVar6 = (longlong *)plVar1[9];
                (**(code **)*plVar1)(plVar1,1);
                plVar1 = plVar6;
              }
              if (lStack_50 == 0x180879250) {
                return iVar3;
              }
              ___V_YAXPEAX_Z();
              return iVar3;
            }
            cVar2 = FUN_18057a5b0(4);
            if (cVar2 != '\0') {
              uVar4 = FUN_18057a310();
              FUN_18057a4b0(uVar4,4,&UNK_1807d2308,&UNK_1807d2290,CONCAT44(uVar7,0x46f));
            }
            puStack_88 = &UNK_1807d4448;
            if (lStack_30 != 0x180879250) {
              ___V_YAXPEAX_Z();
            }
            puStack_88 = &UNK_1807ec820;
            plVar1 = plStack_60;
            while (plVar1 != (longlong *)0x0) {
              plVar6 = (longlong *)plVar1[9];
              (**(code **)*plVar1)(plVar1,1);
              plVar1 = plVar6;
            }
            if (lStack_50 == 0x180879250) {
              return iVar3;
            }
            ___V_YAXPEAX_Z();
            return iVar3;
          }
          break;
        }
      }
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        FUN_18057a4b0(uVar4,4,&UNK_1807d2328,&UNK_1807d2290,CONCAT44(uVar7,0x468));
      }
      puStack_88 = &UNK_1807d4448;
      if (lStack_30 != 0x180879250) {
        ___V_YAXPEAX_Z();
      }
      puStack_88 = &UNK_1807ec820;
      plVar1 = plStack_60;
      while (plVar1 != (longlong *)0x0) {
        plVar6 = (longlong *)plVar1[9];
        (**(code **)*plVar1)(plVar1,1);
        plVar1 = plVar6;
      }
      if (lStack_50 != 0x180879250) {
        ___V_YAXPEAX_Z();
      }
      iVar3 = -0x1ffffdf9;
    }
  }
  return iVar3;
}

