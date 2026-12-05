
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_180169290(longlong param_1,longlong *param_2,longlong param_3)

{
  longlong *plVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined1 auStack_88 [32];
  longlong local_68;
  undefined8 local_60;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  ulonglong local_38;
  
  local_60 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  *(undefined4 *)(param_1 + 0x18) = 0;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined4 *)(param_1 + 0x28) = 0;
  local_68 = param_1;
  plVar1 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  uVar2 = (**(code **)(*plVar1 + 0x2d0))(plVar1,param_2,param_3);
  *(undefined8 *)(param_1 + 8) = uVar2;
  local_40 = 0xf;
  local_48 = 0;
  local_58 = 0;
  FUN_180006300(&local_58,&DAT_1802094e8,3);
  lVar3 = FUN_1801837b0(*(undefined8 *)(param_3 + 0x68),&local_58);
  FUN_18016beb0(param_1 + 0x10,
                *(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar3 + 0x3c) * 4));
  if (0xf < local_40) {
    operator_delete((void *)CONCAT71(uStack_57,local_58));
  }
  local_40 = 0xf;
  local_48 = 0;
  local_58 = 0;
  FUN_180006300(&local_58,"value",5);
  lVar3 = FUN_1801837b0(*(undefined8 *)(param_3 + 0x68),&local_58);
  *(undefined4 *)(param_1 + 0x28) =
       *(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar3 + 0x3c) * 4);
  if (0xf < local_40) {
    operator_delete((void *)CONCAT71(uStack_57,local_58));
  }
  (**(code **)(**(longlong **)(param_1 + 8) + 0x58))(*(longlong **)(param_1 + 8),param_1);
  return param_1;
}

