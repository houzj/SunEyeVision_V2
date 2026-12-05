
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 FUN_1801d7f60(char *param_1)

{
  undefined1 uVar1;
  char *pcVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  byte bVar5;
  int iVar6;
  longlong lVar7;
  undefined1 auStack_58 [32];
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  if (*(longlong *)(param_1 + 0x10) != 0) {
    pcVar2 = param_1;
    if (0xf < *(ulonglong *)(param_1 + 0x18)) {
      pcVar2 = *(char **)param_1;
    }
    if (((byte)(*pcVar2 + 0xbfU) < 0x3a) &&
       ((0x3ffffff43ffffffU >> ((longlong)(char)(*pcVar2 + 0xbfU) & 0x3fU) & 1) != 0)) {
      puVar3 = (undefined8 *)FUN_18008d0b0(param_1,local_38,1);
      iVar6 = 0;
      if (puVar3[2] != 0) {
        lVar7 = 0;
        do {
          puVar4 = puVar3;
          if (0xf < (ulonglong)puVar3[3]) {
            puVar4 = (undefined8 *)*puVar3;
          }
          if ((0x19 < (byte)(*(char *)((longlong)puVar4 + lVar7) + 0x9fU)) &&
             ((bVar5 = *(char *)((longlong)puVar4 + lVar7) - 0x30, 0x2f < bVar5 ||
              ((0x87fffffe03ffU >> ((longlong)(char)bVar5 & 0x3fU) & 1) == 0)))) {
            uVar1 = 0;
            goto LAB_1801d802b;
          }
          iVar6 = iVar6 + 1;
          lVar7 = lVar7 + 1;
        } while ((ulonglong)(longlong)iVar6 < (ulonglong)puVar3[2]);
      }
      uVar1 = 1;
LAB_1801d802b:
      if (0xf < local_20) {
        operator_delete(local_38[0]);
      }
      return uVar1;
    }
  }
  return 0;
}

