
undefined8 FUN_18008cb60(short *param_1,longlong param_2)

{
  undefined8 uStack_18;
  
  if (param_1[1] == 3) {
    if (((*param_1 == 4) || (*param_1 == 3)) || (*param_1 == 5)) {
      uStack_18 = FUN_18008ecf0(1,0,param_2,param_2 + 0x56);
      FUN_180088f10(uStack_18,param_1,*(undefined4 *)(param_2 + 0xb0),
                    *(undefined4 *)(param_2 + 0xac),*(undefined4 *)(param_2 + 0xb4));
    }
    else if (((*param_1 == 2) || (*param_1 == 0)) || (*param_1 == 1)) {
      uStack_18 = FUN_18008ecf0(0,0,param_2,param_2 + 0x4a);
      FUN_180088f10(uStack_18,param_1,*(undefined4 *)(param_2 + 0x98),
                    *(undefined4 *)(param_2 + 0x94),*(undefined4 *)(param_2 + 0x9c));
    }
    else {
      uStack_18 = 0;
    }
  }
  else {
    uStack_18 = FUN_18008bf90(param_2,param_2 + 0x2c);
    FUN_180088f10(uStack_18,param_1,*(undefined4 *)(param_2 + 0x5c),*(undefined4 *)(param_2 + 0x58),
                  *(undefined4 *)(param_2 + 0x60));
  }
  return uStack_18;
}

