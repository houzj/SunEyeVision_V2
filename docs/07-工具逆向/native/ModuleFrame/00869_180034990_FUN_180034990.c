
/* WARNING: Removing unreachable block (ram,0x0001800349b8) */

undefined8 FUN_180034990(undefined8 *param_1,__uint64 param_2)

{
  void *pvVar1;
  undefined8 uVar2;
  
  uVar2 = 0;
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  if (param_2 != 0) {
    pvVar1 = operator_new(param_2);
    if (pvVar1 == (void *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    *param_1 = pvVar1;
    param_1[1] = pvVar1;
    param_1[2] = (longlong)pvVar1 + param_2;
    uVar2 = CONCAT71((int7)((longlong)pvVar1 + param_2 >> 8),1);
  }
  return uVar2;
}

