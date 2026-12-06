
undefined8 FUN_18008c970(short *param_1,undefined8 param_2,int param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined1 auStack_d8 [184];
  short *psStack_20;
  undefined8 uStack_18;
  int iStack_c;
  undefined8 uStack_8;
  
  psStack_20 = param_1;
  uStack_18 = param_2;
  iStack_c = param_3;
  func_0x000180746610(auStack_d8,0,0xb8);
  if (*psStack_20 == 2) {
    if (psStack_20[1] == 3) {
      FUN_18008caa0(uStack_18,auStack_d8);
    }
    else {
      FUN_18008cb00(uStack_18,auStack_d8);
    }
  }
  else {
    func_0x000180746604(auStack_d8,uStack_18,(longlong)iStack_c);
  }
  lVar1 = FUN_18008cb60(psStack_20,auStack_d8);
  if (lVar1 == 0) {
    uStack_8 = 0;
  }
  else {
    uVar2 = func_0x0001800024dc(lVar1);
    FUN_180001158(lVar1);
    uStack_8 = uVar2;
  }
  return uStack_8;
}

