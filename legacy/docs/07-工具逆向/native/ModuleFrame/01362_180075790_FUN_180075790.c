
void * FUN_180075790(undefined8 param_1,void *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  if ((param_2 == (void *)0x0) && (param_2 = operator_new(0x48), param_2 == (void *)0x0)) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  if (param_2 != (void *)0x0) {
    FUN_1800767a0(param_2,param_1,param_3,param_4,uVar1);
  }
  return param_2;
}

