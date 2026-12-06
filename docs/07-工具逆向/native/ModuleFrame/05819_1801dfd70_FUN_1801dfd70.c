
void FUN_1801dfd70(undefined8 param_1,uint param_2,undefined8 param_3,longlong *param_4,
                  longlong *param_5)

{
  uint uVar1;
  char cVar2;
  undefined1 uVar3;
  undefined4 uVar4;
  byte local_70;
  char local_6f;
  
  uVar4 = 0;
  cVar2 = (**(code **)(*param_4 + 8))(param_4,param_2 >> 3,&local_70);
  if (cVar2 == '\0') {
LAB_1801dfe0a:
    (**(code **)(*param_5 + 8))(param_5,param_3,param_2);
  }
  else {
    uVar3 = 0;
    uVar1 = *(uint *)(&DAT_180210690 + (ulonglong)local_70 * 4);
    if ((local_6f == '\0') || ((param_2 & 7) != 2)) {
LAB_1801dfde6:
      if (uVar1 != (param_2 & 7)) goto LAB_1801dfe0a;
    }
    else {
      cVar2 = FUN_1801e3200(uVar1);
      if (cVar2 == '\0') goto LAB_1801dfde6;
      uVar3 = 1;
    }
    FUN_1801dfe30(param_1,param_2 >> 3,uVar3,&local_70,param_3,param_5,uVar4);
  }
  return;
}

