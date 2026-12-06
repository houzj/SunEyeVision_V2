
undefined8
FUN_18071e530(undefined8 param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
             undefined8 *param_5,longlong *param_6)

{
  longlong *plVar1;
  undefined8 *puVar2;
  char cVar3;
  longlong lVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  longlong lStack_48;
  longlong alStack_40 [5];
  
  uVar6 = 0xfffffffffffffffe;
  uVar5 = 0;
  if (param_2 != param_3) {
    for (; param_4 != param_5; param_4 = param_4 + 1) {
      while( true ) {
        cVar3 = FUN_18071fe70(&stack0x00000038,*param_4,*param_2);
        lVar4 = param_6[4];
        puVar2 = *(undefined8 **)(lVar4 + 8);
        if (cVar3 != '\0') break;
        if (puVar2 < *(undefined8 **)(lVar4 + 0x10)) {
          *puVar2 = *param_2;
          *(longlong *)(param_6[4] + 8) = *(longlong *)(param_6[4] + 8) + 8;
        }
        else {
          if (puVar2 != (undefined8 *)0x0) {
            *puVar2 = *param_2;
          }
          lVar4 = param_6[4];
          plVar1 = (longlong *)(lVar4 + 8);
          *plVar1 = *plVar1 + 8;
          *(undefined8 *)(param_6[4] + 0x10) = *(undefined8 *)(lVar4 + 8);
        }
        param_2 = param_2 + 1;
        if (param_2 == param_3) goto code_r0x00018071e630;
      }
      if (puVar2 < *(undefined8 **)(lVar4 + 0x10)) {
        *puVar2 = *param_4;
        *(longlong *)(param_6[4] + 8) = *(longlong *)(param_6[4] + 8) + 8;
      }
      else {
        if (puVar2 != (undefined8 *)0x0) {
          *puVar2 = *param_4;
        }
        lVar4 = param_6[4];
        plVar1 = (longlong *)(lVar4 + 8);
        *plVar1 = *plVar1 + 8;
        *(undefined8 *)(param_6[4] + 0x10) = *(undefined8 *)(lVar4 + 8);
      }
    }
  }
code_r0x00018071e630:
  uStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0;
  uStack_50 = 0;
  lStack_48 = param_6[4];
  lVar4 = FUN_18071e810(alStack_40,param_2,param_3,&uStack_68,uVar5,uVar6);
  param_6[4] = *(longlong *)(lVar4 + 0x20);
  if (alStack_40[0] != 0) {
    func_0x000180745cac();
  }
  uStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0;
  uStack_50 = 0;
  lStack_48 = param_6[4];
  FUN_18071e810(param_1,param_4,param_5,&uStack_68,uVar5,uVar6);
  if (*param_6 != 0) {
    func_0x000180745cac();
  }
  return param_1;
}

