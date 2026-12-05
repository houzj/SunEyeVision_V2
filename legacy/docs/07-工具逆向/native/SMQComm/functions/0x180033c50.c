// rea decompile_all
// name: FUN_180033c50
// address: 0x180033c50
// body: available
// range: 0x180033c50-0x180033e0d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180033c50(longlong param_1)

{
  LPCRITICAL_SECTION lpCriticalSection;
  longlong lVar1;
  longlong *plVar2;
  undefined2 uVar3;
  undefined1 uVar4;
  char cVar5;
  DWORD DVar6;
  int iVar7;
  undefined8 uVar8;
  undefined4 uVar9;
  undefined8 local_58;
  undefined8 uStack_50;
  undefined8 local_48;
  undefined8 uStack_40;
  undefined4 local_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined8 local_28;
  
  if (*(int *)(param_1 + 0x1e0) == 0) {
    do {
      if (((undefined8 *)(param_1 + 0x1d0) != (undefined8 *)0x0) &&
         (DVar6 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x1d0),100), DVar6 == 0)) {
        if (*(int *)(param_1 + 0x1e0) != 0) {
          return;
        }
        lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x1a8);
        if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(lpCriticalSection);
        }
        if (*(longlong *)(param_1 + 0x1a0) == 0) {
          if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
            LeaveCriticalSection(lpCriticalSection);
          }
        }
        else {
          lVar1 = **(longlong **)(param_1 + 0x198);
          local_58 = *(undefined8 *)(lVar1 + 0x10);
          uStack_50 = *(undefined8 *)(lVar1 + 0x18);
          local_48 = *(undefined8 *)(lVar1 + 0x20);
          uStack_40 = *(undefined8 *)(lVar1 + 0x28);
          local_38 = *(undefined4 *)(lVar1 + 0x30);
          uStack_34 = *(undefined4 *)(lVar1 + 0x34);
          uStack_30 = *(undefined4 *)(lVar1 + 0x38);
          uStack_2c = *(undefined4 *)(lVar1 + 0x3c);
          local_28 = *(undefined8 *)(lVar1 + 0x40);
          plVar2 = (longlong *)**(undefined8 **)(param_1 + 0x198);
          *(longlong *)plVar2[1] = *plVar2;
          *(longlong *)(*plVar2 + 8) = plVar2[1];
          *(longlong *)(param_1 + 0x1a0) = *(longlong *)(param_1 + 0x1a0) + -1;
          operator_delete(plVar2);
          if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
            LeaveCriticalSection(lpCriticalSection);
          }
          uVar8 = CONCAT44(uStack_2c,uStack_30);
          iVar7 = FUN_180032870(param_1,&local_58,uStack_40,local_38,uVar8,(undefined4)local_28);
          uVar9 = (undefined4)((ulonglong)uVar8 >> 0x20);
          if ((iVar7 != 0) && (cVar5 = FUN_180002bf0(4), cVar5 != '\0')) {
            uVar4 = local_48._5_1_;
            uVar3 = (undefined2)local_48;
            uVar8 = FUN_180002910();
            FUN_180002af0(uVar8,4,
                          "[%s@%d] SendDataToClient failed, err:%d, client socket handle:%d,cmd id:%d, rsp status:%d"
                          ,"CMQCommBaseServer::DoAsynSendDataToClientTask",CONCAT44(uVar9,0x30a),
                          iVar7,CONCAT44(uStack_2c,uStack_30),uVar3,uVar4);
          }
        }
      }
    } while (*(int *)(param_1 + 0x1e0) == 0);
  }
  return;
}

