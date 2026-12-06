
int FUN_180185a80(int param_1,longlong *param_2,undefined8 param_3,int param_4)

{
  int iVar1;
  int aiStack_438 [2];
  undefined1 auStack_430 [1028];
  int iStack_2c;
  longlong lStack_28;
  int iStack_1c;
  longlong *plStack_18;
  undefined8 uStack_10;
  int iStack_8;
  int iStack_4;
  
  lStack_28 = *param_2;
  iStack_4 = param_4;
  if (param_4 == 0) {
    plStack_18 = param_2;
    uStack_10 = param_3;
    if (param_1 == 0) {
      aiStack_438[0] = 0;
      aiStack_438[1] = 6;
      iStack_8 = 0;
      iStack_1c = 0;
      while (iVar1 = func_0x000180002d0c(lStack_28 + 0x40,1,0), iVar1 == 1) {
        Sleep(0);
      }
      iStack_2c = FUN_1801856a0(lStack_28 + 0x28,aiStack_438);
      func_0x000180002d04(lStack_28 + 0x40,0);
      if (iStack_2c == 0) {
        FUN_1801857b0(lStack_28);
      }
    }
    else if (param_1 == 3) {
      iStack_8 = 0;
      iStack_1c = 3;
      while (iVar1 = func_0x000180002d0c(lStack_28 + 0x40,1,0), iVar1 == 1) {
        Sleep(0);
      }
      iStack_2c = FUN_1801856a0(lStack_28 + 0x28,uStack_10);
      func_0x000180002d04(lStack_28 + 0x40,0);
      if (iStack_2c == 0) {
        FUN_1801857b0(lStack_28);
      }
    }
    else if (param_1 == 4) {
      aiStack_438[1] = 0;
      iStack_1c = param_1;
      iStack_8 = param_4;
      func_0x0001807466a6(auStack_430,lStack_28 + 0x54);
      aiStack_438[0] = func_0x00018074668e(lStack_28 + 0x54);
      aiStack_438[0] = aiStack_438[0] + 1;
      FUN_180146ce0(plStack_18,aiStack_438,0);
    }
    iStack_4 = 0;
  }
  return iStack_4;
}

