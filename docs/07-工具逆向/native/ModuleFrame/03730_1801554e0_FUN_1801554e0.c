
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801554e0(int param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  char cVar2;
  undefined1 auStack_98 [32];
  undefined8 local_78;
  undefined *local_68;
  undefined8 uStack_60;
  undefined8 local_58;
  undefined8 *puStack_50;
  undefined4 local_48;
  undefined4 uStack_44;
  undefined8 *puStack_40;
  undefined *local_38 [2];
  ulonglong local_28;
  
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if (param_1 < 100) {
    if (param_1 < 10) {
      if (param_1 < 0) {
        local_68 = (undefined *)CONCAT44(local_68._4_4_,param_1);
        local_58 = DAT_1802a66e8;
        uVar1 = local_58;
        puStack_50 = local_38;
        local_38[0] = local_68;
        local_58._0_4_ = (undefined4)DAT_1802a66e8;
        local_58._4_4_ = (undefined4)((ulonglong)DAT_1802a66e8 >> 0x20);
        local_48 = (undefined4)local_58;
        uStack_44 = local_58._4_4_;
        local_68 = &DAT_1802359b0;
        uStack_60 = 5;
        local_78 = 0;
        local_58 = uVar1;
        puStack_40 = puStack_50;
        FUN_18001d550(&local_58,0x802359b0,&local_68,&local_48);
        return;
      }
      if ((ulonglong)param_2[3] < param_2[2] + 1) {
        (**(code **)*param_2)(param_2);
      }
      cVar2 = (char)param_1 + '0';
      *(undefined1 *)(param_2[2] + param_2[1]) = 0x30;
      param_2[2] = param_2[2] + 1;
      if ((ulonglong)param_2[3] < param_2[2] + 1) {
        (**(code **)*param_2)(param_2);
      }
    }
    else {
      cVar2 = (char)(param_1 / 10);
      if ((ulonglong)param_2[3] < param_2[2] + 1) {
        (**(code **)*param_2)(param_2);
      }
      *(char *)(param_2[2] + param_2[1]) = cVar2 + '0';
      param_2[2] = param_2[2] + 1;
      cVar2 = (char)param_1 + cVar2 * -10 + '0';
      if ((ulonglong)param_2[3] < param_2[2] + 1) {
        (**(code **)*param_2)(param_2);
        *(char *)(param_2[2] + param_2[1]) = cVar2;
        param_2[2] = param_2[2] + 1;
        return;
      }
    }
    *(char *)(param_2[2] + param_2[1]) = cVar2;
    param_2[2] = param_2[2] + 1;
  }
  else {
    FUN_180155420();
  }
  return;
}

