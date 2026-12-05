
longlong * FUN_1805fb6a0(longlong *param_1)

{
  longlong lVar1;
  
  lVar1 = *param_1;
  do {
    if (lVar1 == 0) {
DAT_1805fb6ec:
      __3_YAXPEAX_Z(param_1[4]);
      __3_YAXPEAX_Z(param_1);
      return param_1;
    }
    lVar1 = *param_1;
    if (lVar1 == param_1[2]) {
      if ((lVar1 != 0) && (lVar1 == param_1[2])) {
        *(undefined8 *)(lVar1 + 8) = 0;
      }
      goto DAT_1805fb6ec;
    }
    lVar1 = *(longlong *)(lVar1 + 0x10);
    free(*param_1);
    *param_1 = lVar1;
  } while( true );
}

