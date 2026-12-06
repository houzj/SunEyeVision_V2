
undefined4 * FUN_180744870(undefined4 *param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong lVar3;
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined8 uStack_28;
  undefined8 uStack_20;
  undefined1 auStack_18 [16];
  
  uStack_30 = 0;
  plVar1 = (longlong *)FUN_1807450b0(auStack_18);
  plVar2 = (longlong *)*plVar1;
  uStack_20 = plVar1[1];
  if (plVar2 == (longlong *)0x0) {
    uStack_28 = plVar2;
    plVar2 = (longlong *)calloc(1,0x1b0);
    if (plVar2 != (longlong *)0x0) {
      plVar2[2] = (longlong)plVar2;
      *(undefined4 *)(plVar2 + 3) = 0;
      uStack_20 = uStack_20 & 0xffffffff00000000;
      goto code_r0x0001807448cf;
    }
  }
  else {
code_r0x0001807448cf:
    lRam0000000180878b68 = lRam0000000180878b68 + 1;
    *plVar2 = lRam0000000180878b68;
    *(undefined8 *)((longlong)plVar2 + 0x184) = 0;
    *(undefined4 *)((longlong)plVar2 + 0x18c) = 0;
    *(undefined4 *)(plVar2 + 0x32) = 1;
    plVar2[7] = 0;
    plVar2[6] = 0;
    plVar2[0x2e] = 0;
    plVar2[0x2f] = 0;
    uStack_28 = plVar2;
    lVar3 = CreateEventA(0,1,0);
    plVar2[8] = lVar3;
    if (lVar3 != 0) {
      uStack_38 = (undefined4)uStack_28;
      uStack_34 = uStack_28._4_4_;
      uStack_30 = (undefined4)uStack_20;
      uStack_2c = uStack_20._4_4_;
      goto code_r0x00018074494a;
    }
    uStack_28 = (longlong *)plVar2[2];
    uStack_20 = plVar2[3];
    FUN_180745200(&uStack_28);
  }
  uStack_38 = 0;
  uStack_34 = 0;
code_r0x00018074494a:
  *param_1 = uStack_38;
  param_1[1] = uStack_34;
  param_1[2] = uStack_30;
  param_1[3] = uStack_2c;
  return param_1;
}

