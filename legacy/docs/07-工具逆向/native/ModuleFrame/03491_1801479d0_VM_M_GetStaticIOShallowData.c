
void VM_M_GetStaticIOShallowData(void)

{
                    /* 0x1479d0  139  VM_M_GetStaticIOShallowData */
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  FUN_18012dd40();
  return;
}

