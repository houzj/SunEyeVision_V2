
undefined8 * FUN_1807076a0(undefined8 *param_1,uint param_2)

{
  *param_1 = &UNK_18076de38;
  FUN_1807183c0();
  if (((longlong *)param_1[4] != (longlong *)0x0) && (*(longlong *)param_1[4] == 0)) {
    func_0x000180745ca0();
  }
  FUN_1805714c0(param_1 + 1);
  *param_1 = &UNK_18076cc70;
  if ((param_2 & 1) != 0) {
    func_0x000180745cac(param_1);
  }
  return param_1;
}

