
undefined8 FUN_1801658a0(longlong param_1)

{
  longlong *plVar1;
  
  if ((((param_1 != 0) && (*(longlong *)(param_1 + 0x30) != 0)) &&
      (*(longlong *)(param_1 + 0x38) != 0)) &&
     (((plVar1 = *(longlong **)(param_1 + 0x28), plVar1 != (longlong *)0x0 && (*plVar1 == param_1))
      && ((int)plVar1[1] - 0x3f34U < 0x20)))) {
    return 0;
  }
  return 1;
}

