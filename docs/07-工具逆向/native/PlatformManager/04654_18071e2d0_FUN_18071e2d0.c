
void FUN_18071e2d0(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined1 param_4)

{
  undefined8 uVar1;
  undefined8 uVar2;
  char cVar3;
  undefined1 auStackX_20 [8];
  
  uVar1 = *param_1;
  uVar2 = *param_2;
  auStackX_20[0] = param_4;
  cVar3 = func_0x00018071fdc0(auStackX_20,uVar2,uVar1);
  if (cVar3 != '\0') {
    *param_2 = uVar1;
    *param_1 = uVar2;
  }
  uVar1 = *param_3;
  cVar3 = func_0x00018071fdc0(auStackX_20,uVar1,*param_2);
  if (cVar3 != '\0') {
    *param_3 = *param_2;
    *param_2 = uVar1;
    uVar2 = *param_1;
    cVar3 = func_0x00018071fdc0(auStackX_20,uVar1,uVar2);
    if (cVar3 != '\0') {
      *param_2 = uVar2;
      *param_1 = uVar1;
    }
  }
  return;
}

