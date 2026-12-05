
void FUN_1800077a0(int param_1,longlong param_2,byte *param_3)

{
  uint uVar1;
  
  for (uVar1 = param_1 * 8; 0x7f < uVar1; uVar1 = uVar1 >> 7) {
    *param_3 = (byte)uVar1 | 0x80;
    param_3 = param_3 + 1;
  }
  *param_3 = (byte)uVar1;
  thunk_FUN_1801a7420(param_2 >> 0x3f ^ param_2 * 2,param_3 + 1);
  return;
}

