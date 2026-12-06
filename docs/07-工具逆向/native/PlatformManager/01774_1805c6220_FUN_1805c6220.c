
int FUN_1805c6220(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                 undefined8 param_5,undefined8 param_6,undefined8 param_7,undefined8 param_8,
                 undefined8 param_9,undefined8 param_10,undefined8 param_11,undefined8 param_12,
                 undefined8 param_13,undefined8 param_14,undefined8 param_15,undefined8 param_16,
                 undefined8 param_17)

{
  char cVar1;
  int iVar2;
  longlong lVar3;
  longlong *plVar4;
  undefined8 uVar5;
  char *pcVar6;
  undefined8 in_stack_ffffffffffffff38;
  undefined4 uVar7;
  undefined *puStack_50;
  undefined4 uStack_48;
  undefined1 uStack_44;
  longlong lStack_40;
  undefined8 *puStack_38;
  undefined8 *puStack_30;
  
  uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffff38 >> 0x20);
  lVar3 = FUN_180746068(0x70,0x180878bb9);
  if (lVar3 == 0) {
    plVar4 = (longlong *)0x0;
  }
  else {
    plVar4 = (longlong *)FUN_1806ace60(lVar3);
  }
  lVar3 = 0;
  if (plVar4 == (longlong *)0x0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807d24a0,&UNK_1807d2398,CONCAT44(uVar7,0x54d));
    }
    iVar2 = -0x1ffffffd;
  }
  else {
    iVar2 = FUN_1805c5f40();
    if (iVar2 == 0) {
      puStack_50 = &UNK_1807d43f8;
      uStack_48 = 0;
      uStack_44 = 0;
      lStack_40 = 0x180879250;
      puStack_38 = (undefined8 *)0x0;
      uVar5 = SUB168(ZEXT816(4) * ZEXT816(7),0);
      if (SUB168(ZEXT816(4) * ZEXT816(7),8) != 0) {
        uVar5 = 0xffffffffffffffff;
      }
      puStack_38 = (undefined8 *)func_0x000180745af4(uVar5);
      *puStack_38 = 4;
      *(undefined1 *)((longlong)puStack_38 + 0x14) = 0;
      puStack_38[1] = 4;
      func_0x000180746604(puStack_38 + 2,&UNK_1807d194c,*puStack_38);
      puStack_30 = (undefined8 *)0x0;
      uVar5 = SUB168(ZEXT816(4) * ZEXT816(7),0);
      if (SUB168(ZEXT816(4) * ZEXT816(7),8) != 0) {
        uVar5 = 0xffffffffffffffff;
      }
      puStack_30 = (undefined8 *)func_0x000180745af4(uVar5);
      *puStack_30 = 1;
      *(undefined1 *)((longlong)puStack_30 + 0x11) = 0;
      puStack_30[1] = 1;
      func_0x000180746604(puStack_30 + 2,&UNK_1807d1954,*puStack_30);
      cVar1 = (**(code **)(*plVar4 + 0x80))(plVar4,&puStack_50);
      if (cVar1 == '\0') {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar5 = FUN_18057a310();
          FUN_18057a4b0(uVar5,4,&UNK_1807d2450,&UNK_1807d2398,CONCAT44(param_5._4_4_,0x562));
        }
        iVar2 = -0x1fffff01;
        if (puStack_30 != (undefined8 *)0x180879250) {
          ___V_YAXPEAX_Z();
        }
        if (puStack_38 != (undefined8 *)0x180879250) {
          ___V_YAXPEAX_Z();
        }
        if (lStack_40 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
      }
      else {
        pcVar6 = (char *)(lStack_40 + 0x10);
        if (*pcVar6 != '\0') {
          lVar3 = -1;
          do {
            lVar3 = lVar3 + 1;
          } while (pcVar6[lVar3] != '\0');
        }
        FUN_180577de0(param_3,pcVar6,lVar3);
        if (puStack_30 != (undefined8 *)0x180879250) {
          ___V_YAXPEAX_Z();
        }
        if (puStack_38 != (undefined8 *)0x180879250) {
          ___V_YAXPEAX_Z();
        }
        if (lStack_40 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
      }
    }
    else {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar5 = FUN_18057a310();
        FUN_18057a4b0(uVar5,4,&UNK_1807d2480,&UNK_1807d2398,CONCAT44(param_5._4_4_,0x557),param_6,
                      param_7,param_8,param_9,param_10,param_11,param_12,param_13,param_14,param_15,
                      param_16,param_17);
      }
    }
    (**(code **)*plVar4)(plVar4,1);
  }
  return iVar2;
}

