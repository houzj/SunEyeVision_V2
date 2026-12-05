// rea decompile_all
// name: FUN_1800156b0
// address: 0x1800156b0
// body: available
// range: 0x1800156b0-0x180015c50 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_1800156b0(longlong param_1,undefined8 *param_2,undefined4 *param_3,undefined8 *param_4)

{
  void *pvVar1;
  size_t sVar2;
  char *_Src;
  undefined *_Src_00;
  int iVar3;
  longlong lVar4;
  longlong lVar5;
  ulonglong uVar6;
  char *pcVar7;
  size_t sVar8;
  
  sVar8 = 0;
  lVar5 = param_2[3] + SUB168(SEXT816(-0x29406b2a1a85bd43) * SEXT816((longlong)param_2[3]),8);
  lVar5 = (lVar5 >> 0x17) - (lVar5 >> 0x3f);
  if ((*(longlong *)(param_1 + 0x18) != lVar5) || (*(longlong *)(param_1 + 0x30) == 0)) {
    *(undefined8 *)(param_1 + 0x30) = 0;
    if (*(longlong *)(param_1 + 0x38) == 0) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x5b;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_18001cb90(param_3[5] + 0x76c,param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x2d;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_18001cce0(param_3[4] + 1,param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x2d;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_18001cce0(param_3[3],param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x20;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_18001cce0(param_3[2],param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x3a;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_18001cce0(param_3[1],param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x3a;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_18001cce0(*param_3,param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x2e;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    *(longlong *)(param_1 + 0x18) = lVar5;
  }
  pvVar1 = *(void **)(param_1 + 0x28);
  sVar2 = *(size_t *)(param_1 + 0x30);
  uVar6 = (longlong)pvVar1 + (param_4[2] - (longlong)pvVar1) + sVar2;
  if ((ulonglong)param_4[3] < uVar6) {
    (**(code **)*param_4)(param_4,uVar6);
  }
  memmove((void *)(param_4[2] + param_4[1]),pvVar1,sVar2);
  param_4[2] = uVar6;
  lVar5 = param_2[3];
  lVar4 = SUB168(SEXT816(-0x29406b2a1a85bd43) * SEXT816(lVar5),8) + lVar5;
  iVar3 = (int)(lVar5 / 10000) + ((int)(lVar4 >> 0x17) - (int)(lVar4 >> 0x3f)) * -1000;
  FUN_18001f610(iVar3,iVar3,param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x5d;
  param_4[2] = param_4[2] + 1;
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  lVar5 = param_4[2];
  if (param_2[1] != 0) {
    if ((ulonglong)param_4[3] < lVar5 + 1U) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x5b;
    param_4[2] = param_4[2] + 1;
    pvVar1 = (void *)*param_2;
    sVar2 = param_2[1];
    if (pvVar1 != (void *)0x0) {
      uVar6 = param_4[2] + sVar2;
      if ((ulonglong)param_4[3] < uVar6) {
        (**(code **)*param_4)(param_4,uVar6);
      }
      memmove((void *)(param_4[2] + param_4[1]),pvVar1,sVar2);
      param_4[2] = uVar6;
    }
    if ((ulonglong)param_4[3] < param_4[2] + 1) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x5d;
    param_4[2] = param_4[2] + 1;
    if ((ulonglong)param_4[3] < param_4[2] + 1) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
    param_4[2] = param_4[2] + 1;
    lVar5 = param_4[2];
  }
  if ((ulonglong)param_4[3] < lVar5 + 1U) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x5b;
  param_4[2] = param_4[2] + 1;
  param_2[5] = param_4[2];
  _Src_00 = (&PTR_s_trace_18005cb50)[(longlong)*(int *)(param_2 + 2) * 2];
  sVar2 = *(size_t *)(&DAT_18005cb58 + (longlong)*(int *)(param_2 + 2) * 0x10);
  if (_Src_00 != (undefined *)0x0) {
    uVar6 = param_4[2] + sVar2;
    if ((ulonglong)param_4[3] < uVar6) {
      (**(code **)*param_4)(param_4,uVar6);
    }
    memmove((void *)(param_4[2] + param_4[1]),_Src_00,sVar2);
    param_4[2] = uVar6;
  }
  param_2[6] = param_4[2];
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x5d;
  param_4[2] = param_4[2] + 1;
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  lVar5 = param_4[2];
  if (*(int *)(param_2 + 8) != 0) {
    if ((ulonglong)param_4[3] < lVar5 + 1U) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x5b;
    param_4[2] = param_4[2] + 1;
    _Src = (char *)param_2[7];
    if (*_Src != '\0') {
      sVar8 = 0xffffffffffffffff;
      do {
        sVar8 = sVar8 + 1;
      } while (_Src[sVar8] != '\0');
    }
    pcVar7 = _Src + param_4[2] + (sVar8 - (longlong)_Src);
    if ((char *)param_4[3] < pcVar7) {
      (**(code **)*param_4)(param_4,pcVar7);
    }
    memmove((void *)(param_4[2] + param_4[1]),_Src,sVar8);
    param_4[2] = pcVar7;
    if ((char *)param_4[3] < pcVar7 + 1) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x3a;
    param_4[2] = param_4[2] + 1;
    FUN_18001cb90(*(undefined4 *)(param_2 + 8),param_4);
    if ((ulonglong)param_4[3] < param_4[2] + 1) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x5d;
    param_4[2] = param_4[2] + 1;
    if ((ulonglong)param_4[3] < param_4[2] + 1) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
    param_4[2] = param_4[2] + 1;
    lVar5 = param_4[2];
  }
  pvVar1 = (void *)param_2[10];
  sVar8 = param_2[0xb];
  if (pvVar1 != (void *)0x0) {
    uVar6 = lVar5 + sVar8;
    if ((ulonglong)param_4[3] < uVar6) {
      (**(code **)*param_4)(param_4,uVar6);
    }
    memmove((void *)(param_4[2] + param_4[1]),pvVar1,sVar8);
    param_4[2] = uVar6;
  }
  return;
}

