
void FUN_18071cf90(longlong param_1,undefined8 param_2,longlong *param_3,longlong param_4,
                  longlong param_5,undefined8 param_6)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  longlong lStack_50;
  longlong alStack_48 [6];
  
  for (; param_4 * 2 <= param_5; param_5 = param_5 + param_4 * -2) {
    lVar2 = param_1 + param_4 * 8;
    lVar1 = lVar2 + param_4 * 8;
    uStack_70 = 0;
    uStack_68 = 0;
    uStack_60 = 0;
    uStack_58 = 0;
    lStack_50 = param_3[4];
    lVar2 = FUN_18071e530(alStack_48,param_1,lVar2,lVar2,lVar1,&uStack_70,param_6);
    param_3[4] = *(longlong *)(lVar2 + 0x20);
    if (alStack_48[0] != 0) {
      func_0x000180745cac();
    }
    param_1 = lVar1;
  }
  lStack_50 = param_3[4];
  uStack_70 = 0;
  uStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0;
  if (param_4 < param_5) {
    lVar2 = param_1 + param_4 * 8;
    FUN_18071e530(alStack_48,param_1,lVar2,lVar2,param_2,&uStack_70,param_6);
  }
  else {
    FUN_18071e810(alStack_48,param_1,param_2,&uStack_70);
  }
  if (alStack_48[0] != 0) {
    func_0x000180745cac();
  }
  if (*param_3 != 0) {
    func_0x000180745cac();
  }
  return;
}

