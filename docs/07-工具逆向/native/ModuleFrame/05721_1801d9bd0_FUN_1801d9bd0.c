
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d9bd0(undefined8 *param_1,char *param_2,longlong param_3,undefined8 param_4,
                  undefined8 param_5,undefined8 param_6,undefined8 param_7,undefined8 param_8,
                  undefined8 param_9,undefined8 param_10,undefined8 param_11,undefined8 param_12)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  undefined8 *puVar6;
  char *_Dst;
  int iVar7;
  undefined8 *puVar8;
  longlong lVar9;
  longlong alStack_238 [25];
  undefined8 uStack_170;
  undefined1 auStack_168 [32];
  undefined1 local_148 [4];
  undefined4 local_144;
  undefined8 local_140;
  undefined1 local_138;
  undefined7 uStack_137;
  undefined8 local_128;
  ulonglong local_120;
  undefined1 local_118;
  undefined7 uStack_117;
  undefined8 local_108;
  ulonglong local_100;
  undefined1 local_f8 [64];
  longlong local_b8 [10];
  undefined8 local_68;
  ulonglong local_58;
  
  local_140 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_168;
  puVar6 = (undefined8 *)0x0;
  local_144 = 0;
  local_b8[0] = param_3;
  local_b8[1] = param_4;
  local_b8[2] = param_5;
  local_b8[3] = param_6;
  local_b8[4] = param_7;
  local_b8[5] = param_8;
  local_b8[6] = param_9;
  local_b8[7] = param_10;
  local_b8[8] = param_11;
  local_b8[9] = param_12;
  local_68 = 0;
  puVar4 = puVar6;
  puVar8 = puVar6;
  if (*param_2 != '\0') {
    do {
      iVar7 = (int)puVar8;
      if (*(char *)((longlong)puVar4 + (longlong)param_2) == '$') {
        cVar1 = param_2[(longlong)puVar4 + 1];
        if ((byte)(cVar1 - 0x30U) < 10) {
          if (*(int *)(local_b8[cVar1 + -0x30] + 8) == -1) {
            local_120 = 0xf;
            local_128 = 0;
            local_138 = 0;
            lVar9 = -1;
            do {
              lVar9 = lVar9 + 1;
            } while (param_2[lVar9] != '\0');
            uStack_170 = 0x1801d9d06;
            FUN_180006300(&local_138,param_2);
            local_148[0] = 0;
            uStack_170 = 0x1801d9d1c;
            uVar2 = FUN_1801af090(&local_118,&local_138);
            uStack_170 = 0x1801d9d3a;
            uVar3 = FUN_180193b80(local_f8,2,
                                  "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\stubs\\substitute.cc"
                                 );
            puVar4 = puVar6;
            while ((param_3 != 0 && (*(int *)(param_3 + 8) != -1))) {
              puVar4 = (undefined8 *)(ulonglong)((int)puVar4 + 1);
              puVar6 = (undefined8 *)((longlong)puVar6 + 1);
              param_3 = local_b8[(longlong)puVar6];
            }
            uStack_170 = 0x1801d9d6a;
            uVar3 = FUN_180193d70(uVar3,"strings::Substitute format string invalid: asked for \"$");
            uStack_170 = 0x1801d9d74;
            uVar3 = FUN_180193ce0(uVar3,cVar1 + -0x30);
            uStack_170 = 0x1801d9d83;
            uVar3 = FUN_180193d70(uVar3,"\", but only ");
            uStack_170 = 0x1801d9d8d;
            uVar3 = FUN_180193ce0(uVar3,puVar4);
            uStack_170 = 0x1801d9d9c;
            uVar3 = FUN_180193d70(uVar3," args were given.  Full format string was: \"");
            uStack_170 = 0x1801d9da7;
            uVar2 = FUN_180193cb0(uVar3,uVar2);
            uStack_170 = 0x1801d9db6;
            uVar2 = FUN_180193d70(uVar2,&DAT_18020ce60);
            uStack_170 = 0x1801d9dc3;
            FUN_180193ca0(local_148,uVar2);
            uStack_170 = 0x1801d9dce;
            FUN_180193c40(local_f8);
            if (0xf < local_100) {
              uStack_170 = 0x1801d9de1;
              operator_delete((void *)CONCAT71(uStack_117,local_118));
            }
LAB_1801d9df4:
            local_100 = 0xf;
            local_108 = 0;
            local_118 = 0;
            if (local_120 < 0x10) {
              return;
            }
            uStack_170 = 0x1801d9e0a;
            operator_delete((void *)CONCAT71(uStack_137,local_138));
            return;
          }
          puVar8 = (undefined8 *)(ulonglong)(uint)(iVar7 + *(int *)(local_b8[cVar1 + -0x30] + 8));
          puVar4 = (undefined8 *)((longlong)puVar4 + 1);
        }
        else {
          if (cVar1 != '$') {
            local_120 = 0xf;
            local_128 = 0;
            local_138 = 0;
            lVar9 = -1;
            do {
              lVar9 = lVar9 + 1;
            } while (param_2[lVar9] != '\0');
            uStack_170 = 0x1801d9e3b;
            FUN_180006300(&local_138,param_2);
            local_148[0] = 0;
            uStack_170 = 0x1801d9e51;
            uVar2 = FUN_1801af090(&local_118,&local_138);
            uStack_170 = 0x1801d9e6f;
            uVar3 = FUN_180193b80(local_f8,2,
                                  "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\stubs\\substitute.cc"
                                 );
            uStack_170 = 0x1801d9e7f;
            uVar3 = FUN_180193d70(uVar3,"Invalid strings::Substitute() format string: \"");
            uStack_170 = 0x1801d9e8a;
            uVar2 = FUN_180193cb0(uVar3,uVar2);
            uStack_170 = 0x1801d9e99;
            uVar2 = FUN_180193d70(uVar2,&DAT_18020ce60);
            uStack_170 = 0x1801d9ea6;
            FUN_180193ca0(local_148,uVar2);
            uStack_170 = 0x1801d9eb1;
            FUN_180193c40(local_f8);
            if (0xf < local_100) {
              uStack_170 = 0x1801d9ec4;
              operator_delete((void *)CONCAT71(uStack_117,local_118));
            }
            goto LAB_1801d9df4;
          }
          puVar8 = (undefined8 *)(ulonglong)(iVar7 + 1);
          puVar4 = (undefined8 *)((longlong)puVar4 + 1);
        }
      }
      else {
        puVar8 = (undefined8 *)(ulonglong)(iVar7 + 1);
      }
      puVar4 = (undefined8 *)((longlong)puVar4 + 1);
    } while (*(char *)((longlong)puVar4 + (longlong)param_2) != '\0');
    if ((int)puVar8 != 0) {
      iVar7 = *(int *)(param_1 + 2);
      uVar5 = (ulonglong)(iVar7 + (int)puVar8);
      if ((ulonglong)param_1[2] < uVar5) {
        uStack_170 = 0x1801d9f24;
        FUN_18003b480(param_1,uVar5 - param_1[2],0);
      }
      else {
        param_1[2] = uVar5;
        puVar4 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar4 = (undefined8 *)*param_1;
        }
        *(undefined1 *)(uVar5 + (longlong)puVar4) = 0;
      }
      puVar4 = puVar6;
      if ((param_1[2] != 0) && (puVar4 = param_1, 0xf < (ulonglong)param_1[3])) {
        puVar4 = (undefined8 *)*param_1;
      }
      _Dst = (char *)((longlong)puVar4 + (longlong)iVar7);
      cVar1 = *param_2;
      while (cVar1 != '\0') {
        if (*(char *)((longlong)puVar6 + (longlong)param_2) == '$') {
          cVar1 = param_2[(longlong)puVar6 + 1];
          if ((byte)(cVar1 - 0x30U) < 10) {
            puVar4 = (undefined8 *)alStack_238[cVar1];
            uStack_170 = 0x1801d9f76;
            memcpy(_Dst,(void *)*puVar4,(longlong)*(int *)(puVar4 + 1));
            _Dst = _Dst + *(int *)(puVar4 + 1);
            puVar6 = (undefined8 *)((longlong)puVar6 + 1);
          }
          else if (cVar1 == '$') {
            *_Dst = '$';
            _Dst = _Dst + 1;
            puVar6 = (undefined8 *)((longlong)puVar6 + 1);
          }
        }
        else {
          *_Dst = *(char *)((longlong)puVar6 + (longlong)param_2);
          _Dst = _Dst + 1;
        }
        puVar6 = (undefined8 *)((longlong)puVar6 + 1);
        cVar1 = *(char *)((longlong)puVar6 + (longlong)param_2);
      }
    }
  }
  return;
}

