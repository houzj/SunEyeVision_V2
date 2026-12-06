
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801b2df0(longlong param_1,undefined8 *param_2,undefined8 param_3)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  longlong *plVar4;
  uint uVar5;
  undefined8 uVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined8 *_Buf2;
  ulonglong _Size;
  undefined1 auStack_98 [32];
  undefined4 local_78 [2];
  undefined8 local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_40;
  
  local_70 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_78[0] = 0;
  uVar6 = FUN_1801b1ee0(&local_68,param_2,local_78);
  plVar7 = (longlong *)FUN_1801b35a0(param_1 + 0x20,uVar6);
  if (0xf < local_50) {
    operator_delete((void *)CONCAT71(uStack_67,local_68));
  }
  local_50 = 0xf;
  local_58 = 0;
  local_68 = 0;
  uVar6 = 0;
  if (plVar7 != *(longlong **)(param_1 + 0x20)) {
    do {
      plVar8 = plVar7 + 4;
      uVar2 = param_2[2];
      _Buf2 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        _Buf2 = (undefined8 *)*param_2;
      }
      uVar3 = plVar7[6];
      if (0xf < (ulonglong)plVar7[7]) {
        plVar8 = (longlong *)*plVar8;
      }
      _Size = uVar2;
      if (uVar3 < uVar2) {
        _Size = uVar3;
      }
      if (_Size == 0) {
        uVar5 = 0;
      }
      else {
        uVar5 = memcmp(plVar8,_Buf2,_Size);
      }
      if (uVar5 == 0) {
        if (uVar3 < uVar2) {
          return uVar6;
        }
        uVar5 = (uint)(uVar3 != uVar2);
      }
      if (uVar5 != 0) {
        return uVar6;
      }
      FUN_18001ef50(param_3,plVar7 + 8);
      uVar6 = 1;
      if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
        plVar8 = (longlong *)plVar7[2];
        if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar8 + 0x19);
          plVar7 = plVar8;
          plVar8 = (longlong *)*plVar8;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar8 + 0x19);
            plVar7 = plVar8;
            plVar8 = (longlong *)*plVar8;
          }
        }
        else {
          cVar1 = *(char *)(plVar7[1] + 0x19);
          plVar4 = (longlong *)plVar7[1];
          plVar8 = plVar7;
          while ((plVar7 = plVar4, cVar1 == '\0' && (plVar8 == (longlong *)plVar7[2]))) {
            cVar1 = *(char *)(plVar7[1] + 0x19);
            plVar4 = (longlong *)plVar7[1];
            plVar8 = plVar7;
          }
        }
      }
    } while (plVar7 != *(longlong **)(param_1 + 0x20));
  }
  return uVar6;
}

