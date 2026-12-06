
/* WARNING: Removing unreachable block (ram,0x000180153912) */
/* WARNING: Removing unreachable block (ram,0x000180153918) */

undefined8 *
FUN_180153890(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,undefined8 *param_4,
             undefined8 *param_5,undefined4 *param_6)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  undefined8 local_58;
  longlong lStack_50;
  undefined1 local_48 [16];
  undefined8 local_38;
  undefined8 local_30;
  
  uVar2 = 0xfffffffffffffffe;
  *(undefined4 *)(param_1 + 1) = 1;
  *(undefined4 *)((longlong)param_1 + 0xc) = 1;
  *param_1 = std::_Ref_count_obj<spdlog::async_logger>::vftable;
  puVar1 = param_1 + 2;
  if (puVar1 != (undefined8 *)0x0) {
    lStack_50 = param_5[1];
    local_58 = *param_5;
    if (lStack_50 != 0) {
      LOCK();
      *(int *)(lStack_50 + 0xc) = *(int *)(lStack_50 + 0xc) + 1;
      UNLOCK();
    }
    local_30 = 0xf;
    local_38 = 0;
    local_48[0] = 0;
    puVar3 = puVar1;
    FUN_18001f540(local_48,param_2);
    FUN_180153750(puVar1,local_48,*param_3,*param_4,&local_58,*param_6,uVar2,puVar3);
  }
  return param_1;
}

