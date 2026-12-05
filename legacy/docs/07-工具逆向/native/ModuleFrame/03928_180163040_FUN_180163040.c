
undefined8 FUN_180163040(longlong param_1)

{
  int iVar1;
  longlong *plVar2;
  
  if ((((param_1 != 0) && (*(longlong *)(param_1 + 0x30) != 0)) &&
      (*(longlong *)(param_1 + 0x38) != 0)) &&
     ((plVar2 = *(longlong **)(param_1 + 0x28), plVar2 != (longlong *)0x0 && (*plVar2 == param_1))))
  {
    iVar1 = (int)plVar2[1];
    if (((iVar1 - 0x2aU < 0x3e) &&
        ((0x2002000088008001U >> ((ulonglong)(iVar1 - 0x2aU) & 0x3f) & 1) != 0)) ||
       ((iVar1 == 0x71 || (iVar1 == 0x29a)))) {
      return 0;
    }
  }
  return 1;
}

