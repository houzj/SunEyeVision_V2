
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_UpdateModuleNode(undefined4 param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  undefined1 auStack_238 [32];
  undefined8 local_218;
  undefined8 uStack_210;
  undefined8 local_208;
  undefined8 uStack_200;
  undefined4 local_1f8;
  undefined4 uStack_1f4;
  undefined4 uStack_1f0;
  undefined4 uStack_1ec;
  undefined4 local_1e8;
  undefined4 uStack_1e4;
  undefined4 uStack_1e0;
  undefined4 uStack_1dc;
  undefined1 local_118 [256];
  ulonglong local_18;
  
                    /* 0x139eb0  241  VM_M_UpdateModuleNode */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_238;
  if (param_2 == (undefined8 *)0x0) {
    uVar1 = 0xe0000001;
  }
  else {
    memset((void *)((longlong)&local_218 + 1),0,0xff);
    memset(local_118,0,0x100);
    local_218 = *param_2;
    uStack_210 = param_2[1];
    local_208 = param_2[2];
    uStack_200 = param_2[3];
    local_1f8 = *(undefined4 *)(param_2 + 4);
    uStack_1f4 = *(undefined4 *)((longlong)param_2 + 0x24);
    uStack_1f0 = *(undefined4 *)(param_2 + 5);
    uStack_1ec = *(undefined4 *)((longlong)param_2 + 0x2c);
    local_1e8 = *(undefined4 *)(param_2 + 6);
    uStack_1e4 = *(undefined4 *)((longlong)param_2 + 0x34);
    uStack_1e0 = *(undefined4 *)(param_2 + 7);
    uStack_1dc = *(undefined4 *)((longlong)param_2 + 0x3c);
    uVar1 = VM_M_UpdateModuleNodeEx(param_1,&local_218);
  }
  return uVar1;
}

