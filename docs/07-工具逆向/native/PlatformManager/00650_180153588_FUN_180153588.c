
ulonglong FUN_180153588(undefined8 param_1,int *param_2,longlong param_3,undefined8 param_4,
                       int param_5,undefined4 param_6,undefined4 param_7,undefined4 param_8)

{
  int iVar1;
  ulonglong uVar2;
  
  *(undefined4 *)(param_3 + 0x50) = 0;
  *(undefined4 *)(param_3 + 0xc) = param_7;
  *(undefined4 *)(param_3 + 0x10) = param_6;
  *(undefined4 *)(param_3 + 0x4c) = 0x5c;
  *(undefined4 *)(param_3 + 0x54) = 0x5c;
  *(int *)(param_3 + 0x58) = param_5;
  func_0x000180746604(param_3 + 0x5c,param_4,(longlong)param_5);
  *param_2 = param_5 + 0x5c;
  uVar2 = FUN_180146ce0(param_1,param_2,param_8);
  iVar1 = (int)uVar2;
  if ((iVar1 != 0) && (uVar2 = uVar2 & 0xffffffff, iVar1 != 9)) {
    uVar2 = 0x2000002;
  }
  return uVar2;
}

