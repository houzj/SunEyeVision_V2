
undefined8 * FUN_1806fa790(undefined8 *param_1,uint param_2)

{
  longlong lVar1;
  
  *param_1 = &UNK_18076ae70;
  lVar1 = param_1[2];
  if ((lVar1 != 0) && (param_1[1] == 0)) {
    FUN_1807055d0(lVar1);
    func_0x000180745cac(lVar1);
  }
  FUN_1806e5610(param_1 + 5);
  if ((param_2 & 1) != 0) {
    func_0x000180745cac(param_1);
  }
  return param_1;
}

