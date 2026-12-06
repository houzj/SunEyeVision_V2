
void FUN_18000b600(void)

{
  longlong lVar1;
  
  lVar1 = DAT_1802b2080;
  if (DAT_1802b2070 == 0) {
    FUN_1800080b0();
  }
  *(longlong *)(lVar1 + 0x20) = DAT_1802b2070;
  if (DAT_1802b2090 == 0) {
    FUN_1800080b0();
  }
  *(longlong *)(lVar1 + 0x28) = DAT_1802b2090;
  if (DAT_1802b2078 == 0) {
    FUN_1800080b0();
  }
  *(longlong *)(lVar1 + 0x30) = DAT_1802b2078;
  if (DAT_1802b2168 == 0) {
    FUN_1800080b0();
  }
  *(longlong *)(lVar1 + 0x50) = DAT_1802b2168;
  return;
}

