
undefined4
FUN_1805cc350(undefined8 param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4,
             undefined8 param_5,undefined8 param_6,undefined8 param_7,undefined8 param_8,
             undefined8 param_9,undefined8 param_10,undefined8 param_11)

{
  longlong *plVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong *plVar6;
  undefined8 in_stack_ffffffffffffff28;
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
    uVar3 = 0xe0000001;
  }
  else {
    cVar2 = FUN_18057a5b0(0);
    uVar3 = (undefined4)((ulonglong)in_stack_ffffffffffffff28 >> 0x20);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      in_stack_ffffffffffffff28 = CONCAT44(uVar3,0xba9);
      FUN_18057a4b0(uVar4,0,&UNK_1807d37f0,&UNK_1807d3810,in_stack_ffffffffffffff28);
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
    uVar3 = (undefined4)((ulonglong)in_stack_ffffffffffffff28 >> 0x20);
    plVar1 = plStack_60;
    if (lVar5 == 0) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        FUN_18057a4b0(uVar4,4,&UNK_1807d37d8,&UNK_1807d3810,CONCAT44(uVar3,0xbb0));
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
      uVar3 = 0xe0000201;
    }
    else {
      for (; plVar1 != (longlong *)0x0; plVar1 = (longlong *)plVar1[9]) {
        lVar5 = (**(code **)(*plVar1 + 0x30))(plVar1);
        uVar3 = (undefined4)((ulonglong)in_stack_ffffffffffffff28 >> 0x20);
        if (lVar5 != 0) {
          lVar5 = (**(code **)(*plVar1 + 0x30))(plVar1);
          if (lVar5 != 0) {
            uVar3 = FUN_1805cc210(param_6,lVar5,param_3,param_4,param_5,param_6,param_7,param_8,
                                  param_9,param_10,param_11);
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
              return uVar3;
            }
            ___V_YAXPEAX_Z();
            return uVar3;
          }
          break;
        }
      }
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        FUN_18057a4b0(uVar4,4,&UNK_1807d3898,&UNK_1807d3810,CONCAT44(uVar3,0xbbd));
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
      uVar3 = 0xe0000207;
    }
  }
  return uVar3;
}

