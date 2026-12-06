
undefined8 FUN_180084b48(undefined8 *param_1,int *param_2)

{
  int iVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined8 uStackX_18;
  longlong lStackX_20;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined *puStack_58;
  undefined4 auStack_50 [2];
  undefined8 uStack_48;
  undefined8 *puStack_40;
  undefined4 uStack_38;
  undefined8 uStack_30;
  undefined8 uStack_28;
  
  uVar3 = 0;
  uStackX_18 = 0;
  uStack_68 = 0;
  if (iRam000000018085db78 == 0) {
    uVar2 = GetModuleHandleA(&UNK_180778420);
    pcRam000000018085db80 = (code *)GetProcAddress(uVar2,&UNK_180778658);
    pcRam000000018085db88 = (code *)GetProcAddress(uVar2,&UNK_180778640);
    pcRam000000018085db90 = (code *)GetProcAddress(uVar2,&UNK_180778628);
    pcRam000000018085db98 = (code *)GetProcAddress(uVar2,&UNK_180778620);
    iRam000000018085db78 = 1;
  }
  puStack_58 = &UNK_1807785f0;
  puStack_40 = &uStack_60;
  uStack_60 = CONCAT44(uStack_60._4_4_,0x2c002c);
  auStack_50[0] = 0x30;
  uStack_48 = 0;
  uStack_38 = 0x40;
  uStack_30 = 0;
  uStack_28 = 0;
  iVar1 = (*pcRam000000018085db80)(&uStackX_18,4,auStack_50);
  if (iVar1 < 0) {
    uVar3 = 0;
  }
  else {
    lStackX_20 = (longlong)*param_2;
    uStack_60 = *param_1;
    uVar2 = GetCurrentProcess();
    iVar1 = (*pcRam000000018085db88)
                      (uStackX_18,uVar2,&uStack_68,0,lStackX_20,&uStack_60,&lStackX_20,2,0,2);
    if (-1 < iVar1) {
      *param_2 = (int)lStackX_20;
      *param_1 = uStack_60;
      iVar1 = *param_2;
      uVar3 = func_0x000180746094((longlong)iVar1);
      func_0x000180746604(uVar3,uStack_68,(longlong)iVar1);
      (*pcRam000000018085db90)(uStackX_18,uStack_68);
    }
    (*pcRam000000018085db98)(uStackX_18);
  }
  return uVar3;
}

