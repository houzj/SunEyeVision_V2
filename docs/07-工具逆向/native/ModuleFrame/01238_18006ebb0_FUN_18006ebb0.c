
longlong * FUN_18006ebb0(longlong *param_1)

{
  longlong lVar1;
  
  lVar1 = *param_1;
  do {
    if (lVar1 == 0) {
LAB_18006ebfc:
      operator_delete((void *)param_1[4]);
      operator_delete(param_1);
      return param_1;
    }
    lVar1 = *param_1;
    if (lVar1 == param_1[2]) {
      if ((lVar1 != 0) && (lVar1 == param_1[2])) {
        *(undefined8 *)(lVar1 + 8) = 0;
      }
      goto LAB_18006ebfc;
    }
    lVar1 = *(longlong *)(lVar1 + 0x10);
    free((void *)*param_1);
    *param_1 = lVar1;
  } while( true );
}

