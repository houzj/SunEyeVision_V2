
void FUN_180731fd0(undefined8 param_1,uint param_2,undefined8 param_3,longlong *param_4,
                  longlong *param_5)

{
  uint uVar1;
  char cVar2;
  undefined1 uVar3;
  undefined4 uVar4;
  byte bStack_70;
  char cStack_6f;
  
  uVar4 = 0;
  cVar2 = (**(code **)(*param_4 + 8))(param_4,param_2 >> 3,&bStack_70);
  if (cVar2 == '\0') {
code_r0x00018073206a:
    (**(code **)(*param_5 + 8))(param_5,param_3,param_2);
  }
  else {
    uVar3 = 0;
    uVar1 = *(uint *)(&UNK_180769370 + (ulonglong)bStack_70 * 4);
    if ((cStack_6f == '\0') || ((param_2 & 7) != 2)) {
code_r0x000180732046:
      if (uVar1 != (param_2 & 7)) goto code_r0x00018073206a;
    }
    else {
      cVar2 = FUN_180735460(uVar1);
      if (cVar2 == '\0') goto code_r0x000180732046;
      uVar3 = 1;
    }
    FUN_180732090(param_1,param_2 >> 3,uVar3,&bStack_70,param_3,param_5,uVar4);
  }
  return;
}

