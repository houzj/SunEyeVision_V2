
void FUN_1801ab2d0(longlong *param_1,longlong *param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 local_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined4 local_40;
  undefined8 uStack_30;
  undefined8 local_28;
  undefined8 local_18;
  
  lVar2 = (**(code **)(*param_1 + 0x78))();
  if (*(char *)(lVar2 + 0xc) == '\0') {
    local_78._4_4_ = 0;
    local_40 = 2;
    uStack_30 = uStack_70;
    local_18 = 0;
    local_28 = uStack_68;
  }
  else {
    local_40 = 1;
    local_18 = **(undefined8 **)(lVar2 + 0x10);
  }
  local_78 = CONCAT44(local_78._4_4_,local_40);
  puVar1 = (undefined8 *)*param_2;
  *puVar1 = local_78;
  puVar1[1] = 0;
  puVar1[2] = uStack_30;
  puVar1[3] = local_28;
  puVar1[4] = 0;
  puVar1[5] = local_18;
  return;
}

