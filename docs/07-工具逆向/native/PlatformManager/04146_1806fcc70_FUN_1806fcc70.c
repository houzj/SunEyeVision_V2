
void FUN_1806fcc70(longlong *param_1,longlong *param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined4 uStack_40;
  undefined8 uStack_30;
  undefined8 uStack_28;
  undefined8 uStack_18;
  
  lVar2 = (**(code **)(*param_1 + 0x78))();
  if (*(char *)(lVar2 + 0xc) == '\0') {
    uStack_78._4_4_ = 0;
    uStack_40 = 2;
    uStack_30 = uStack_70;
    uStack_18 = 0;
    uStack_28 = uStack_68;
  }
  else {
    uStack_40 = 1;
    uStack_18 = **(undefined8 **)(lVar2 + 0x10);
  }
  uStack_78 = CONCAT44(uStack_78._4_4_,uStack_40);
  puVar1 = (undefined8 *)*param_2;
  *puVar1 = uStack_78;
  puVar1[1] = 0;
  puVar1[2] = uStack_30;
  puVar1[3] = uStack_28;
  puVar1[4] = 0;
  puVar1[5] = uStack_18;
  return;
}

