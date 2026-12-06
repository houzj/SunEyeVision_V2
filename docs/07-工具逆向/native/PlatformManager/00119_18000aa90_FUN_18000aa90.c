
undefined8 FUN_18000aa90(longlong *param_1,longlong param_2,uint param_3)

{
  undefined8 uVar1;
  uint uVar2;
  
  if (*(uint *)((longlong)param_1 + 0x1c) < 0x41) {
    while (param_3 != 0) {
      if ((*(int *)((longlong)param_1 + 0x1c) == 0) && (0x3f < param_3)) {
        uVar1 = FUN_18000a638(param_1,param_2);
        if ((int)uVar1 != 0) {
          return uVar1;
        }
        *param_1 = *param_1 + 0x200;
        param_2 = param_2 + 0x40;
        param_3 = param_3 - 0x40;
      }
      else {
        uVar2 = 0x40 - *(int *)((longlong)param_1 + 0x1c);
        if (param_3 < uVar2) {
          uVar2 = param_3;
        }
        FUN_1800182c0((ulonglong)*(uint *)((longlong)param_1 + 0x1c) + 0x20 + (longlong)param_1,
                      param_2,uVar2);
        *(int *)((longlong)param_1 + 0x1c) = *(int *)((longlong)param_1 + 0x1c) + uVar2;
        param_2 = param_2 + (ulonglong)uVar2;
        param_3 = param_3 - uVar2;
        if (*(int *)((longlong)param_1 + 0x1c) == 0x40) {
          uVar1 = FUN_18000a638(param_1,param_1 + 4);
          if ((int)uVar1 != 0) {
            return uVar1;
          }
          *param_1 = *param_1 + 0x200;
          *(undefined4 *)((longlong)param_1 + 0x1c) = 0;
        }
      }
    }
    uVar1 = 0;
  }
  else {
    uVar1 = 0x10;
  }
  return uVar1;
}

