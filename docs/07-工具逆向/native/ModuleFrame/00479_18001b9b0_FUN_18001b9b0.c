
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001b9b0(undefined8 param_1,undefined8 *param_2,ulonglong param_3)

{
  ulonglong uVar1;
  uint uVar2;
  undefined2 *puVar3;
  ulonglong uVar4;
  undefined1 auStack_68 [32];
  undefined8 local_48;
  undefined1 local_38;
  undefined1 local_37 [2];
  undefined1 auStack_35 [13];
  ulonglong local_28;
  
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  local_38 = 0x25;
  puVar3 = (undefined2 *)local_37;
  if ((param_3 >> 0x20 & 8) != 0) {
    local_37[0] = 0x23;
    puVar3 = (undefined2 *)(local_37 + 1);
  }
  if (-1 < (int)param_3) {
    *puVar3 = 0x2a2e;
    puVar3 = puVar3 + 1;
  }
  *(undefined1 *)puVar3 = 0x4c;
  *(char *)((longlong)puVar3 + 1) = (char)(param_3 >> 0x28);
  *(undefined1 *)(puVar3 + 1) = 0;
LAB_18001ba20:
  do {
    if ((int)param_3 < 0) {
      uVar2 = FUN_18001b980(param_2[1],param_2[3],&local_38,param_1);
    }
    else {
      local_48 = param_1;
      uVar2 = FUN_18001b980(param_2[1],param_2[3],&local_38,param_3 & 0xffffffff);
    }
    if (-1 < (int)uVar2) goto code_r0x00018001ba5a;
  } while (param_2[3] + 1 <= (ulonglong)param_2[3]);
  goto LAB_18001ba6d;
code_r0x00018001ba5a:
  uVar1 = param_2[3];
  if (uVar2 < uVar1) {
    uVar4 = (ulonglong)uVar2;
    if (uVar1 < uVar4) {
      (**(code **)*param_2)(param_2,uVar4);
    }
    param_2[2] = uVar4;
    return;
  }
  if (uVar1 < uVar2 + 1) {
LAB_18001ba6d:
    (**(code **)*param_2)(param_2);
  }
  goto LAB_18001ba20;
}

