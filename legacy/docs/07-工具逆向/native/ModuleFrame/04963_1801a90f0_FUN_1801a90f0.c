
longlong FUN_1801a90f0(longlong param_1,longlong param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  longlong lVar2;
  longlong lVar3;
  longlong local_res8;
  undefined1 local_18 [16];
  
  lVar3 = 0;
  lVar2 = *(longlong *)(*(longlong *)(param_1 + 0x20) + param_2 * 8);
  while (lVar2 != 0) {
    local_res8 = lVar2;
    FUN_1801a7e30(param_3,local_18,0,&local_res8,DAT_1802b164c);
    puVar1 = (undefined8 *)(lVar2 + 0x18);
    lVar2 = *(longlong *)(lVar2 + 0x18);
    lVar3 = lVar3 + 1;
    *puVar1 = 0;
  }
  return lVar3;
}

