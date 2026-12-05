
int FUN_1805cb700(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                 undefined8 param_5,undefined8 param_6,undefined8 *param_7,undefined8 param_8,
                 undefined8 param_9,undefined8 param_10)

{
  char cVar1;
  int iVar2;
  longlong *plVar3;
  undefined8 uVar4;
  char *pcVar5;
  longlong lVar6;
  longlong *plStackX_8;
  undefined8 in_stack_ffffffffffffff68;
  undefined4 uVar7;
  undefined1 *puVar8;
  undefined1 auStack_60 [16];
  undefined *puStack_50;
  undefined4 uStack_48;
  undefined1 uStack_44;
  longlong lStack_40;
  undefined8 *puStack_38;
  undefined8 *puStack_30;
  
  uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffff68 >> 0x20);
  plStackX_8 = param_1;
  plStackX_8 = (longlong *)FUN_180746068(0x70,0x180878bb9);
  if (plStackX_8 == (longlong *)0x0) {
    plVar3 = (longlong *)0x0;
  }
  else {
    plVar3 = (longlong *)FUN_1806ace60(plStackX_8);
  }
  lVar6 = 0;
  plStackX_8 = plVar3;
  if (plVar3 == (longlong *)0x0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807d24a0,&UNK_1807d3650,CONCAT44(uVar7,0xa9d));
    }
    FUN_18059fde0(param_7,&plStackX_8,*(undefined8 *)*param_7,(undefined8 *)*param_7);
    __3_YAXPEAX_Z(*param_7);
    iVar2 = -0x1ffffffd;
  }
  else {
    FUN_18059fa20(auStack_60,param_7);
    puVar8 = auStack_60;
    iVar2 = FUN_1805cb430();
    if (iVar2 == 0) {
      puStack_50 = &UNK_1807d43f8;
      uStack_48 = 0;
      uStack_44 = 0;
      lStack_40 = 0x180879250;
      puStack_38 = (undefined8 *)0x0;
      uVar4 = SUB168(ZEXT816(4) * ZEXT816(7),0);
      if (SUB168(ZEXT816(4) * ZEXT816(7),8) != 0) {
        uVar4 = 0xffffffffffffffff;
      }
      puStack_38 = (undefined8 *)func_0x000180745af4(uVar4);
      *puStack_38 = 4;
      *(undefined1 *)((longlong)puStack_38 + 0x14) = 0;
      puStack_38[1] = 4;
      func_0x000180746604(puStack_38 + 2,&UNK_1807d194c,*puStack_38);
      puStack_30 = (undefined8 *)0x0;
      uVar4 = SUB168(ZEXT816(4) * ZEXT816(7),0);
      if (SUB168(ZEXT816(4) * ZEXT816(7),8) != 0) {
        uVar4 = 0xffffffffffffffff;
      }
      puStack_30 = (undefined8 *)func_0x000180745af4(uVar4);
      *puStack_30 = 1;
      *(undefined1 *)((longlong)puStack_30 + 0x11) = 0;
      puStack_30[1] = 1;
      func_0x000180746604(puStack_30 + 2,&UNK_1807d1954,*puStack_30);
      cVar1 = (**(code **)(*plVar3 + 0x80))(plVar3,&puStack_50);
      if (cVar1 == '\0') {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar4 = FUN_18057a310();
          param_5 = 0xab2;
          FUN_18057a4b0(uVar4,4,&UNK_1807d2450,&UNK_1807d3650,0xab2);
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
        pcVar5 = (char *)(lStack_40 + 0x10);
        if (*pcVar5 != '\0') {
          lVar6 = -1;
          do {
            lVar6 = lVar6 + 1;
          } while (pcVar5[lVar6] != '\0');
        }
        FUN_180577de0(param_2,pcVar5,lVar6);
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
        uVar4 = FUN_18057a310();
        param_5 = 0xaa7;
        FUN_18057a4b0(uVar4,4,&UNK_1807d3630,&UNK_1807d3650,0xaa7,param_6,puVar8,param_8,param_9,
                      param_10);
      }
    }
    (**(code **)*plVar3)(plVar3,1);
    FUN_18059fde0(param_7,&plStackX_8,*(undefined8 *)*param_7,(undefined8 *)*param_7,param_5);
    __3_YAXPEAX_Z(*param_7);
  }
  return iVar2;
}

